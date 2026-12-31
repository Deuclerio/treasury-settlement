using TreasurySettlement.Domain.Exceptions;

namespace TreasurySettlement.Domain.Entities;

public sealed class SettlementInstruction
{
    public Guid Id { get; private set; }
    public Guid BatchId { get; private set; }
    public string ExternalId { get; private set; } = string.Empty;
    public string DebtorIspb { get; private set; } = string.Empty;
    public string CreditorIspb { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private SettlementInstruction()
    {
    }

    public static SettlementInstruction Create(
        Guid batchId,
        string externalId,
        string debtorIspb,
        string creditorIspb,
        decimal amount,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(externalId))
        {
            throw new DomainException("Identificador externo é obrigatório.");
        }

        if (!IsIspb(debtorIspb) || !IsIspb(creditorIspb))
        {
            throw new DomainException("ISPB deve conter 8 dígitos.");
        }

        if (debtorIspb == creditorIspb)
        {
            throw new DomainException("Liquidação interna no mesmo ISPB não entra no lote interbancário.");
        }

        if (amount <= 0)
        {
            throw new DomainException("Valor da instrução deve ser maior que zero.");
        }

        return new SettlementInstruction
        {
            Id = Guid.NewGuid(),
            BatchId = batchId,
            ExternalId = externalId.Trim(),
            DebtorIspb = debtorIspb,
            CreditorIspb = creditorIspb,
            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            CreatedAt = now
        };
    }

    private static bool IsIspb(string value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length == 8 && value.All(char.IsDigit);
}
