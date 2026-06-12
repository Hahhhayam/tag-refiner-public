using MediatR;
using Microsoft.Extensions.Logging;

namespace TagRefiner.Application.Common.Behaviors;

internal sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("Handling {Request}", name);

        try
        {
            var response = await next();
            logger.LogInformation("Handled {Request} successfully", name);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error handling {Request}", name);
            throw;
        }
    }
}
