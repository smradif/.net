namespace _101.Features.DesignPatterns;

public static class CachingEndpoints
{
    /// <summary>Route group for sign-up, sign-in and "who am I".</summary>
    public static RouteGroupBuilder MapCachingGroup(this IEndpointRouteBuilder app) =>
        app.MapGroup("/api/caching")
           .WithTags("Caching");
}
