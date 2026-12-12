using MediatR;
using _101.Infrastructure.Endpoints;
using _101.Infrastructure.DesignPatterns.Repository;
using Microsoft.AspNetCore.Http.HttpResults;

namespace _101.Features.DesignPatterns.Repository.AddCompany;

public class AddCompanyEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDesignPatternGroup().MapPost("/company", async Task<Results<CreatedAtRoute<Company>, ProblemHttpResult>> (AddCompanyCommand request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(request, ct);
            return result is not null ?
            TypedResults.CreatedAtRoute(result, routeName: "ResponseDesignPattern", routeValues: new { id = result.Id }) :
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Company {request.Name} is already exists");
        }).WithName("RepositoryDesignPattern")
          .WithSummary("Handle adding new company");
    }
}
