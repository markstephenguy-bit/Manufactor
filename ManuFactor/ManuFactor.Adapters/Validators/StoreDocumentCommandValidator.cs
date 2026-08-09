using FluentValidation;
using ManuFactor.Contracts.Storage;

namespace ManuFactor.Adapters.Validators;

// First real validator, proving ValidationWrapper's short-circuit behavior
// (build_order M2) against the one concrete Command that exists today.
public sealed class StoreDocumentCommandValidator : AbstractValidator<StoreDocumentCommand>
{
    public StoreDocumentCommandValidator()
    {
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.ContentType).NotEmpty();
    }
}
