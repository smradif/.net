using _101.Infrastructure.ErrorHandling.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// Old style to be used as: app.UseMiddleware<ErrorHandlerMiddleware>();
namespace _101.Infrastructure.ErrorHandling;

public class ErrorHandlerMiddleware(RequestDelegate _next, ILogger<ErrorHandlerMiddleware> _logger)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception error)
        {
            var response = httpContext.Response;
            response.ContentType = "application/json";
            response.StatusCode = error switch
            {
                CompanyNotFoundException => StatusCodes.Status404NotFound,
                BaseException e => (int)e.StatusCode,
                _ => StatusCodes.Status500InternalServerError
            };
            _logger.LogError(error, "An unhandled exception has occurred while executing the request.");

            var problemDetais = new ProblemDetails
            {
                Status = response.StatusCode,
                Title = error.Message
            };
            var result = JsonSerializer.Serialize(problemDetais);
            await response.WriteAsync(result);
        }
    }
}
