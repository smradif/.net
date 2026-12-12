using _101.Infrastructure.DesignPatterns.Factory;
using _101.Infrastructure.DesignPatterns.Pipeline.Rules;
using _101.Infrastructure.DesignPatterns.Repository;
using _101.Infrastructure.DesignPatterns.Strategy;
using _101.Infrastructure.Endpoints;
using FluentValidation;
//using MediatR;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace _101.Features
{
    public static class FeatureExtensions
    {
        public static IServiceCollection AddFeatures(this IServiceCollection services)
        {
            var assembly = typeof(FeatureExtensions).Assembly;

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            services.AddValidatorsFromAssembly(assembly);

            // Stateless helper: Transient, a new instance for every consumer.
            //services.AddTransient<IFileNoGenerator, FileNoGenerator>();

            var endpoints = assembly.DefinedTypes
                .Where(type => type is { IsAbstract: false, IsInterface: false } && type.IsAssignableTo(typeof(IEndpoint)))
                .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type));

            services.TryAddEnumerable(endpoints);

            return services;
        }

        public static IServiceCollection AddPaymentHandlers(this IServiceCollection services, Assembly assembly)
        {
            var handlerType = typeof(IPaymentHandler);

            var implementations = assembly.DefinedTypes
                .Where(type => type is { IsClass: true, IsAbstract: false } && handlerType.IsAssignableFrom(type));

            foreach (var implementation in implementations)
            {
                var methodProperty = implementation.GetProperty(
                    nameof(IPaymentHandler.Method),
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

                if (methodProperty?.GetValue(null) is not PaymentMethod key)
                {
                    throw new InvalidOperationException(
                        $"Payment handler '{implementation.FullName}' must expose a static {nameof(IPaymentHandler.Method)} property.");
                }

                services.Add(ServiceDescriptor.KeyedTransient(handlerType, key, implementation.AsType()));
            }

            return services;
        }

        public static IServiceCollection AddCompanies(this IServiceCollection services)
        {
            services.AddTransient<ICompanyFactory, CompanyFactory>();
            services.AddTransient<MicrosoftCompany>();
            services.AddTransient<AppleCompany>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();

            return services;
        }

        public static IServiceCollection AddMoneyTransferRules(this IServiceCollection services, Assembly assembly)
        {
            var moneyTransferRules = assembly.DefinedTypes
                .Where(type => type is { IsAbstract: false, IsInterface: false } && type.IsAssignableTo(typeof(IRule)))
                .Select(type => ServiceDescriptor.Transient(typeof(IRule), type));

            services.TryAddEnumerable(moneyTransferRules);

            return services;
        }


        public static IEndpointRouteBuilder MapFeatureEndpoints(this IEndpointRouteBuilder app)
        {
            foreach (var endpoint in app.ServiceProvider.GetRequiredService<IEnumerable<IEndpoint>>())
            {
                endpoint.MapEndpoint(app);
            }

            return app;
        }
    }
}
