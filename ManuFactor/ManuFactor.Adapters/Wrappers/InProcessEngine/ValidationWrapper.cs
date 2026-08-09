using FluentValidation;
using FreeMediator;

namespace ManuFactor.Adapters.Wrappers.InProcessEngine;

/// <summary>
/// Layer-3 wrapper. Driver (Layer 4): FluentValidation.
/// Governance.Config / input validation. MediatR pipeline behavior (Phase 0.3,
/// build_order M2) - runs every registered IValidator&lt;TRequest&gt; before the
/// handler executes; a failing validator short-circuits with a ValidationException
/// instead of ever reaching the handler. No validators registered for a given
/// request type is not an error - it just passes through.
/// </summary>
public sealed class ValidationWrapper<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : FreeMediator.Internals.IBaseRequest
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var failures = (await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken))))
                .SelectMany(result => result.Errors)
                .Where(failure => failure is not null)
                .ToList();

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
