using MediatR;
using _101.Infrastructure.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;

namespace _101.Features.DesignPatterns.Strategy;

public class StrategyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDesignPatternGroup().MapPost("/strategy", async Task<Results<Ok<StratgeyResponse>, ProblemHttpResult>> (StrategyCommand request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(request, ct);
            return result is not null ? 
            TypedResults.Ok(result) : 
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Payment method {request.PaymentMethod} is not supported");
        })
            .WithName("StrategyDesignPattern")
            .WithSummary("Handle payment methods");
    }
}
