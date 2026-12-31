using TreasurySettlement.Domain.Enums;
using TreasurySettlement.Domain.Exceptions;

namespace TreasurySettlement.Domain.Entities;

public sealed class SettlementBatch
{
    private readonly List<SettlementInstruction> _instructions = [];

    public Guid Id { get; private set; }
    public DateOnly SettlementDate { get; private set; }
    public BatchStatus Status { get; private set; }
    public DateTimeOffset OpenedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }
    public IReadOnlyCollection<SettlementInstruction> Instructions => _instructions;

    private SettlementBatch()
    {
    }

    public static SettlementBatch Open(DateOnly settlementDate, DateTimeOffset now) =>
        new()
        {
            Id = Guid.NewGuid(),
            SettlementDate = settlementDate,
            Status = BatchStatus.Open,
            OpenedAt = now
        };

    public SettlementInstruction AddInstruction(
        string externalId,
        string debtorIspb,
        string creditorIspb,
        decimal amount,
        DateTimeOffset now)
    {
        EnsureOpen();

        if (_instructions.Any(x => x.ExternalId == externalId))
        {
            throw new DomainException("Instrução já incluída neste lote.");
        }

        var instruction = SettlementInstruction.Create(Id, externalId, debtorIspb, creditorIspb, amount, now);
        _instructions.Add(instruction);
        return instruction;
    }

    public void Close(DateTimeOffset now)
    {
        EnsureOpen();
        if (_instructions.Count == 0)
        {
            throw new DomainException("Não é possível fechar um lote vazio.");
        }

        Status = BatchStatus.Closed;
        ClosedAt = now;
    }

    public void MarkSettled()
    {
        if (Status != BatchStatus.Closed)
        {
            throw new DomainException("Somente lote fechado pode ser liquidado.");
        }

        Status = BatchStatus.Settled;
    }

    public decimal TotalAmount => _instructions.Sum(x => x.Amount);

    private void EnsureOpen()
    {
        if (Status != BatchStatus.Open)
        {
            throw new DomainException("O lote não está aberto.");
        }
    }
}
