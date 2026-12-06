using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using _101.Infrastructure.Endpoints;

namespace _101.Features.DesignPatterns.Pipeline;

public class PipelineEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDesignPatternGroup().MapPost("/pipeline", async Task<Results<Ok<PipelineResponse>, ProblemHttpResult>> (PipelineCommand request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(request, ct);
            return result is not null ?
            TypedResults.Ok(result) :
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Money transfer failed");
        })
            .WithName("PipelineDesignPattern")
            .WithSummary("Handle money transfer");
    }
}
