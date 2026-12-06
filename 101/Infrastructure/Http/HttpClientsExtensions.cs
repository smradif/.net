using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;
using System.Net.Http.Headers;

namespace _101.Infrastructure.Http;

public static class HttpClientsExtensions
{
    /// <summary>
    /// Two outside APIs, two base URLs, two typed clients.
    /// IHttpClientFactory creates the HttpClient for each one and reuses the connections safely.
    /// </summary>
    public static IServiceCollection AddExternalApis(this IServiceCollection services, IConfiguration configuration)
    {
        // Settings from appsettings.json, checked when the app starts (a missing base URL fails fast).
        services.AddOptions<ExternalApiOptions>(ExternalApiOptions.Holidays)
            .Bind(configuration.GetSection("ExternalApis:Holidays"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ExternalApiOptions>(ExternalApiOptions.SmsGateway)
            .Bind(configuration.GetSection("ExternalApis:SmsGateway"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpContextAccessor();
        services.AddTransient<CorrelationIdHandler>();

        // Client 1: public holidays API
        var holidays = services.AddHttpClient<HolidaysClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<ExternalApiOptions>>().Get(ExternalApiOptions.Holidays);
            client.BaseAddress = new Uri(options.BaseUrl);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ClinicFlow/1.0");
        });
        holidays.AddStandardResilienceHandler();               // 1st (outer): retry, timeout, circuit breaker
        holidays.AddHttpMessageHandler<CorrelationIdHandler>(); // 2nd (inner): runs, and logs, once per attempt

        

        return services;
    }
}

