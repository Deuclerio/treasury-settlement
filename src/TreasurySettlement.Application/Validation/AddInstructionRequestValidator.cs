using FluentValidation;
using TreasurySettlement.Application.Contracts;

namespace TreasurySettlement.Application.Validation;

public sealed class AddInstructionRequestValidator : AbstractValidator<AddInstructionRequest>
{
    public AddInstructionRequestValidator()
    {
        RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(80);
        RuleFor(x => x.DebtorIspb).NotEmpty().Length(8);
        RuleFor(x => x.CreditorIspb).NotEmpty().Length(8);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
