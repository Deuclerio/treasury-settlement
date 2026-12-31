using Shouldly;
using TreasurySettlement.Domain.Entities;
using TreasurySettlement.Domain.Enums;
using TreasurySettlement.Domain.Exceptions;

namespace TreasurySettlement.UnitTests.Domain;

public class SettlementBatchTests
{
    [Fact]
    public void Close_ShouldFailWhenBatchIsEmpty()
    {
        var batch = SettlementBatch.Open(new DateOnly(2026, 12, 31), DateTimeOffset.UtcNow);
        Should.Throw<DomainException>(() => batch.Close(DateTimeOffset.UtcNow))
            .Message.ShouldContain("lote vazio");
    }

    [Fact]
    public void AddInstruction_ShouldRejectSameIspb()
    {
        var batch = SettlementBatch.Open(new DateOnly(2026, 12, 31), DateTimeOffset.UtcNow);
        Should.Throw<DomainException>(() =>
            batch.AddInstruction("pix-1", "12345678", "12345678", 10, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Close_ShouldLockBatchAndKeepTotal()
    {
        var now = DateTimeOffset.UtcNow;
        var batch = SettlementBatch.Open(new DateOnly(2026, 12, 31), now);
        batch.AddInstruction("pix-1", "11111111", "22222222", 100.555m, now);
        batch.AddInstruction("pix-2", "11111111", "33333333", 50m, now);

        batch.Close(now);

        batch.Status.ShouldBe(BatchStatus.Closed);
        batch.TotalAmount.ShouldBe(150.56m);
        Should.Throw<DomainException>(() => batch.AddInstruction("pix-3", "11111111", "22222222", 1, now));
    }

    [Fact]
    public void MarkSettled_ShouldRequireClosedBatch()
    {
        var batch = SettlementBatch.Open(new DateOnly(2026, 12, 31), DateTimeOffset.UtcNow);
        Should.Throw<DomainException>(() => batch.MarkSettled());
    }
}
