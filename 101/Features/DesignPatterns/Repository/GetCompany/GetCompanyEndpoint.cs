using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

using _101.Infrastructure.DesignPatterns.Repository;
using _101.Infrastructure.Endpoints;

namespace _101.Features.DesignPatterns.Repository.GetCompany;

public class GetCompanyEndpoint() : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDesignPatternGroup().MapGet("/company/{id:int}", async Task<Results<Ok<Company>, ProblemHttpResult>> (int id, ISender sender, CancellationToken ct) =>
        {
            var request = new CompanyQuery(id);
            var result = await sender.Send(request, ct);
            return result is not null ?
            TypedResults.Ok(result) :
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: $"Company {request.id} is not found");
        })
       .WithName("ResponseDesignPattern")
       .WithSummary("Handle company queries");
    }
}
