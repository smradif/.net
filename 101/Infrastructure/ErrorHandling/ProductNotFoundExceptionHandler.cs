using _101.Infrastructure.ErrorHandling.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace _101.Infrastructure.ErrorHandling;

public class ProductNotFoundExceptionHandler(ILogger<ProductNotFoundExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails();
        logger.LogWarning(exception, "Product not found for {Method} {Path}",
               httpContext.Request.Method, httpContext.Request.Path);

        if (exception is ProductNotFoundException companyException)
        {
            problemDetails.Status = (int)companyException.StatusCode;
            problemDetails.Title = companyException.Message;
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            httpContext.Response.StatusCode = (int)companyException.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
        return false;
    }
}
