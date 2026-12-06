namespace _101.Infrastructure.Auth
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; init; } = "";

        public string Audience { get; init; } = "";

        public string SigningKey { get; init; } = "";

        public int ExpiryMinutes { get; init; } = 60;
    }
}
