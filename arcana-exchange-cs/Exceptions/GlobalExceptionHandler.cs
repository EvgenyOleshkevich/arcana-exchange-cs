using Microsoft.AspNetCore.Diagnostics;

namespace arcana_exchange_cs.Exceptions;
public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            PlayerNotFoundException => StatusCodes.Status404NotFound,
            CardNotFoundException => StatusCodes.Status404NotFound,

            InvalidHoyolabJsonException => StatusCodes.Status400BadRequest,
            InvalidHoyolabHtmlException => StatusCodes.Status400BadRequest,
            BadRequestException => StatusCodes.Status400BadRequest,

            TooManyRequestsException => StatusCodes.Status429TooManyRequests,

            ExternalApiException => StatusCodes.Status502BadGateway,

            _ => StatusCodes.Status500InternalServerError
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new ApiError(exception.Message),
            cancellationToken);

        return true;
    }
}