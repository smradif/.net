
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using _101.Features.DesignPatterns;
using _101.Infrastructure.Endpoints;

namespace _101.Features.Caching.Fusion.Get;

public class FusionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
       app.MapCachingGroup().MapGet("/fusion/{id:int}", async Task<Results<Ok<FusionResponse>, ProblemHttpResult>> (int id, ISender sender, CancellationToken ct) =>
       {
           var request = new FusionCommand(id);
           var result = await sender.Send(request, ct);
           return result.Product is not null ?
           TypedResults.Ok(result) :
           TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Product {request.Id} is not found");
       })
       .WithName("FusionGetCaching")
       .WithSummary("Handle fusion queries");
    }
}
