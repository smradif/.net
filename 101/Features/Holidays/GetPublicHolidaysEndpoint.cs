using _101.Infrastructure.Endpoints;
using _101.Infrastructure.Http;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;

namespace _101.Features.Endpoints.Holidays;

public class GetPublicHolidaysEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/holidays/{year:int}/{countryCode}",
            async Task<Results<Ok<IReadOnlyList<PublicHoliday>>, NoContent, NotFound<string>>> (
                int year,
                string countryCode,
                ISender sender,
                CancellationToken ct) =>
        {
            var request = new GetPublicHolidaysQuery(year, countryCode);
            var result = await sender.Send(request, ct);
            return result.Status switch
            {
                HttpStatusCode.OK => TypedResults.Ok(result.Holidays),
                HttpStatusCode.NoContent => TypedResults.NoContent(),
                _ => TypedResults.NotFound($"Unknown country code '{countryCode}'.")
            };
        }).AllowAnonymous()
        .WithTags("Lookups")
        .WithName("GetPublicHolidays")
        .WithSummary("Get public holidays for a specific year and country.");
    }
}