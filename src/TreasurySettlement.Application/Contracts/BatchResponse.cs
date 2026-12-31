using TreasurySettlement.Domain.Enums;

namespace TreasurySettlement.Application.Contracts;

public sealed record InstructionResponse(
    Guid Id,
    string ExternalId,
    string DebtorIspb,
    string CreditorIspb,
    decimal Amount);

public sealed record BatchResponse(
    Guid Id,
    DateOnly SettlementDate,
    BatchStatus Status,
    decimal TotalAmount,
    int InstructionCount,
    DateTimeOffset OpenedAt,
    DateTimeOffset? ClosedAt,
    IReadOnlyList<InstructionResponse> Instructions);
