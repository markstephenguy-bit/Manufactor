using FreeMediator;
using Microsoft.Extensions.Logging;

namespace ManuFactor.Adapters.Pipeline;

/// <summary>
/// Observability is platform-ambient (no dedicated Wrapper, per the Ports tab) -
/// this is plain Microsoft.Extensions.Logging, not a driver behind a Wrapper.
/// MediatR pipeline behavior (Phase 0.3, build_order M2): logs every dispatch,
/// registered outermost so it captures validation short-circuits too.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : FreeMediator.Internals.IBaseRequest
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        logger.LogInformation("Dispatching {RequestName}", requestName);

        try
        {
            var response = await next();
            logger.LogInformation("Dispatched {RequestName}", requestName);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogInformation(ex, "Dispatch of {RequestName} failed: {Message}", requestName, ex.Message);
            throw;
        }
    }
}
