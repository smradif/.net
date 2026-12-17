
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using _101.Features.DesignPatterns;
using _101.Infrastructure.Endpoints;

namespace _101.Features.Caching.Fusion.Delete;

public class FusionDeleteEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapCachingGroup().MapDelete("/fusion/{id:int}", async Task<Results<NoContent, ProblemHttpResult>> (int id, ISender sender, CancellationToken ct) =>
        {
            var request = new FusionDeleteCommand(id);
            var result = await sender.Send(request, ct);
            return result ?
            TypedResults.NoContent() :
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Product {request.Id} is not found");
        })
        .WithName("FusionDeleteCaching")
        .WithSummary("Handle fusion delete");
    }
}
