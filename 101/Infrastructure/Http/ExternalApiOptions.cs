using System.ComponentModel.DataAnnotations;

namespace _101.Infrastructure.Http
{
    public sealed class ExternalApiOptions
    {
        public const string Holidays = "Holidays";
        public const string SmsGateway = "SmsGateway";

        [Required, Url]
        public string BaseUrl { get; set; } = "";

        /// <summary>Secret: comes from dotnet user-secrets, never from appsettings.json.</summary>
        public string? ApiKey { get; set; }
    }
}
