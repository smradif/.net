using _101.Infrastructure.ErrorHandling.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace _101.Infrastructure.ErrorHandling;

public sealed class GlobalExceptionHandler(
IProblemDetailsService problemDetailsService,
ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    // SQL Server error numbers for "duplicate key" (unique index / unique constraint).
    private static readonly int[] DuplicateKeyErrors = [2601, 2627];

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails();
        if(exception is BaseException baseException)
        {
            httpContext.Response.StatusCode = (int)baseException.StatusCode;
            problemDetails.Title = baseException.Message;
            problemDetails.Status = (int)baseException.StatusCode;
        } else
        {
            problemDetails.Title = exception.Message;
            problemDetails.Status = httpContext.Response.StatusCode;
        }
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        
        logger.LogError("{ProblemDetailsTitle}", problemDetails.Title);
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        
        return true;
        
        //var (statusCode, title) = exception switch
        //{
        //    BadHttpRequestException badRequest => (badRequest.StatusCode, "The request is invalid."),
        //    DbUpdateException { InnerException: SqlException sql } when DuplicateKeyErrors.Contains(sql.Number)
        //        => (StatusCodes.Status409Conflict, "A record with the same unique value already exists."),
        //    _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        //};

        //if (statusCode >= StatusCodes.Status500InternalServerError)
        //{
        //    logger.LogError(exception, "Unhandled exception for {Method} {Path}",
        //        httpContext.Request.Method, httpContext.Request.Path);
        //}

        //httpContext.Response.StatusCode = statusCode;

        //return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        //{
        //    HttpContext = httpContext,
        //    Exception = exception,
        //    ProblemDetails =
        //{
        //    Status = statusCode,
        //    Title = title
        //}
        //});
    }
}
