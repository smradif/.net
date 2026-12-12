using _101.Infrastructure.ErrorHandling.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace _101.Infrastructure.ErrorHandling
{
    public class CompanyNotFoundExceptionHandler(ILogger<CompanyNotFoundExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = new ProblemDetails();
            logger.LogWarning(exception, "Company not found for {Method} {Path}",
                   httpContext.Request.Method, httpContext.Request.Path);

            if (exception is CompanyNotFoundException companyException)
            {
                problemDetails.Status = (int)companyException.StatusCode;
                problemDetails.Title = companyException.Message;
                problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
                httpContext.Response.StatusCode = (int)companyException.StatusCode;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
                return true;
            }

            if (exception is CompanyExistException companyExistException)
            {
                problemDetails.Status = (int)companyExistException.StatusCode;
                problemDetails.Title = companyExistException.Message;
                problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
                httpContext.Response.StatusCode = (int)companyExistException.StatusCode;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
                return true;
            }
            return false;
        }
    }
}
