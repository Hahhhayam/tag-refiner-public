using System.Text.Json;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Common;
using ValidationException = TagRefiner.Application.Common.Exceptions.ValidationException;

namespace TagRefiner.Api.Middleware;

internal sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await WriteErrorAsync(ctx, ex);
        }
    }

    private static Task WriteErrorAsync(HttpContext ctx, Exception ex)
    {
        var (status, title, errors) = ex switch
        {
            ValidationException ve =>
                (StatusCodes.Status422UnprocessableEntity, "Validation failed",
                 ve.Errors.ToDictionary(e => e.Key, e => e.Value)),

            NotFoundException nfe =>
                (StatusCodes.Status404NotFound, nfe.Message,
                 (Dictionary<string, string[]>?)null),

            ConflictException ce =>
                (StatusCodes.Status409Conflict, ce.Message,
                 (Dictionary<string, string[]>?)null),

            DomainException de =>
                (StatusCodes.Status400BadRequest, de.Message,
                 (Dictionary<string, string[]>?)null),

            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.",
                  (Dictionary<string, string[]>?)null),
        };

        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode = status;

        var body = new { title, errors };
        return ctx.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}
