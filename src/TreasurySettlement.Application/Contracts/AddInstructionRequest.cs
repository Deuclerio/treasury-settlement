namespace TreasurySettlement.Application.Contracts;

public sealed record AddInstructionRequest(
    string ExternalId,
    string DebtorIspb,
    string CreditorIspb,
    decimal Amount);
