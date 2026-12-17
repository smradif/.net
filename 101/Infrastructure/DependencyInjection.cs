using _101.Infrastructure.Auth;
using _101.Infrastructure.Caching.Fusion;
using _101.Infrastructure.Caching.NoCaching;
using _101.Infrastructure.ErrorHandling;
using _101.Infrastructure.Utils;
using _101.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using System.Text.Json.Serialization;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Backplane.StackExchangeRedis;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace _101.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, WebApplicationBuilder builder)
        {
            if (builder.Environment.IsDevelopment())
            {
                services.AddSingleton<DevDatabaseHostedService>();
                services.AddHostedService(sp => sp.GetRequiredService<DevDatabaseHostedService>());

                services.AddDbContext<AppDbContext>((sp, options) =>
                {
                    var devDb = sp.GetRequiredService<DevDatabaseHostedService>();
                    options.UseSqlServer(devDb.ConnectionString);
                });
            }
            else
            {
                var connectionString = builder.Configuration.GetConnectionString("101App")
                ?? throw new InvalidOperationException(
                    "Connection string 'ClinicFlow' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:ClinicFlow\" \"...\"");

                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(connectionString));

            }
            services.AddScoped<IFusionRepository, FusionRepository>();
            services.AddScoped<INoCachingRepository, NoCachingRepository>();
            return services;
        }


        public static IServiceCollection AddCache(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Redis");

            services.AddFusionCache()
            .WithDefaultEntryOptions(options =>
            {
                options.Duration = TimeSpan.FromMinutes(5);
                options.DistributedCacheDuration = TimeSpan.FromMinutes(5);
            })
            .WithSerializer(new FusionCacheSystemTextJsonSerializer())
            .WithDistributedCache(options => new RedisCache(new RedisCacheOptions
            {
                Configuration = connectionString
            }))
            .WithBackplane(new RedisBackplane(new RedisBackplaneOptions
            {
                Configuration = connectionString
            }));
            return services;
        }


        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Enums travel as names in JSON: "gender": "Female", not 2.
            services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.Converters.Add(new CustomStringEnumConverterFactory()));

            services.AddValidation();

            // One clock for the whole app: Singleton. Handlers ask TimeProvider for "now" instead of DateTime.UtcNow,
            // so tests can swap in a fake clock.
            services.AddSingleton(TimeProvider.System);

            return services;
        }

        public static IServiceCollection AddExceptionHandlers(this IServiceCollection services)
        {
            services.AddExceptionHandler<ProductNotFoundExceptionHandler>();
            services.AddExceptionHandler<CompanyNotFoundExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            return services;
        }


        /// <summary>
        /// Built-in OpenAPI document generation (.NET 9+). Swagger UI renders it; see Program.cs.
        /// </summary>
        public static IServiceCollection AddApiDocs(this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new()
                    {
                        Title = "ClinicFlow API",
                        Version = "v1",
                        Description = "Patients, doctors and appointments for outpatient clinics."
                    };

                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }
}
