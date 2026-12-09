using _101.Infrastructure.Auth;
using _101.Infrastructure.ErrorHandling;
using _101.Infrastructure.Utils;
using _101.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace _101.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // The connection string is never committed: in development it comes from dotnet user-secrets,
            // in production from an environment variable (ConnectionStrings__ClinicFlow).
            var connectionString = configuration.GetConnectionString("101App")
                ?? throw new InvalidOperationException(
                    "Connection string 'ClinicFlow' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:ClinicFlow\" \"...\"");

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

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
