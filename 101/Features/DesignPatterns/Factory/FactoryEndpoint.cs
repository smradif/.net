using MediatR;
using _101.Infrastructure.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;

namespace _101.Features.DesignPatterns.Factory
{
    public class FactoryEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDesignPatternGroup().MapPost("/factory", async Task<Results<Ok<FactoryResponse>, ProblemHttpResult>> (FactoryCommand request, ISender sender, CancellationToken ct) =>
            {
                var result = await sender.Send(request, ct);
                return result is not null ?
                TypedResults.Ok(result) :
                TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Company {request.name} is not supported");
            })
                .WithName("FactoryDesignPattern")
                .WithSummary("Handle company creation");
        }
    }
}
