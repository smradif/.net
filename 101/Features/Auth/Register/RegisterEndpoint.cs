using MediatR;
using _101.Infrastructure.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using _101.Infrastructure.Validation;

namespace _101.Features.Auth.Register;

public class RegisterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapAuthGroup().MapPost("/register", async Task<Results<Created<RegisterResponse>, ProblemHttpResult>> (
            RegisterCommand request,
            ISender sender, CancellationToken ct) =>
        {
            var user = await sender.Send(request, ct);
            return user is null ?
            TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, title: "User already exists.") :
            TypedResults.Created((string?)null, user);
        })
            .WithName("Register")
            .WithSummary("Register a new user.")
            .WithValidation<RegisterCommand>();
    }
}
