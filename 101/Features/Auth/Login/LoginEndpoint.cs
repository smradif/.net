using _101.Infrastructure.Endpoints;
using _101.Infrastructure.Validation;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace _101.Features.Auth.Login
{
    public class LoginEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapAuthGroup().MapPost("/login", async Task<Results<Ok<LoginResponse>, ProblemHttpResult>> (LoginCommand request, ISender sender, CancellationToken ct) =>
            {
                var response = await sender.Send(request, ct);
                return response is null
               ? TypedResults.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.")
               : TypedResults.Ok(response);
            })
            .WithName("Login")
            .WithSummary("Sign in and get a JWT access token")
            .WithValidation<LoginCommand>();
        }
    }
}
