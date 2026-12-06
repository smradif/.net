namespace _101.Features.DesignPatterns;

public static class DesignPatternsEndpoints
{
    /// <summary>Route group for sign-up, sign-in and "who am I".</summary>
    public static RouteGroupBuilder MapDesignPatternGroup(this IEndpointRouteBuilder app) =>
        app.MapGroup("/api/design-patterns")
           .WithTags("DesignPatterns");
}
