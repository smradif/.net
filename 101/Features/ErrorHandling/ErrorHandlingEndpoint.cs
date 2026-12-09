using _101.Infrastructure.Endpoints;
using _101.Infrastructure.ErrorHandling.Exceptions;

namespace _101.Features.ErrorHandling
{
    public class ErrorHandlingEndpoint : IEndpoint
    {

        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/error-handling", ThrowError)
                .WithName("ErrorHandling")
                .WithTags("ErrorHandling");
        }

        private static IResult ThrowError() =>
            throw new CompanyNotFoundException(Guid.NewGuid());
    }
}
