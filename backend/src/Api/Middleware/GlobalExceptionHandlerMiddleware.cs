using System.Net;
using System.Text.Json;
using FluentValidation;
using iDez.SharedKernel.Exceptions;

namespace iDez.Api.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation error: {Errors}", ex.Errors);
            await WriteResponseAsync(context, HttpStatusCode.BadRequest, new
            {
                status = 400,
                title = "Validation Error",
                errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            });
        }
        catch (ExternalProviderException ex)
        {
            _logger.LogError(ex, "External provider error");
            await WriteResponseAsync(context, HttpStatusCode.BadGateway, new
            {
                status = 502,
                title = "Bad Gateway",
                detail = "Error communicating with external data provider."
            });
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Request timeout to external provider");
            await WriteResponseAsync(context, HttpStatusCode.GatewayTimeout, new
            {
                status = 504,
                title = "Gateway Timeout",
                detail = "External provider request timed out."
            });
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception");
            await WriteResponseAsync(context, HttpStatusCode.InternalServerError, new
            {
                status = 500,
                title = "Internal Server Error",
                detail = "An unexpected error occurred."
            });
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, object body)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
