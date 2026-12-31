using Shouldly;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Application.Contracts;
using TreasurySettlement.Application.Services;
using TreasurySettlement.Application.Validation;
using TreasurySettlement.Domain.Entities;
using TreasurySettlement.Domain.Enums;

namespace TreasurySettlement.UnitTests.Application;

public class SettlementAppServiceTests
{
    [Fact]
    public async Task Close_ShouldWriteOutboxEvent()
    {
        var batches = new InMemoryBatchRepository();
        var outbox = new InMemoryOutboxStore();
        var service = new SettlementAppService(
            batches,
            outbox,
            new InMemoryUnitOfWork(),
            new FixedClock(),
            new AddInstructionRequestValidator());

        var opened = await service.OpenAsync(new OpenBatchRequest(new DateOnly(2026, 12, 31)));
        await service.AddInstructionAsync(opened.Id, new AddInstructionRequest("pix-99", "11111111", "22222222", 80));
        var closed = await service.CloseAsync(opened.Id);

        closed.Status.ShouldBe(BatchStatus.Closed);
        outbox.Items.ShouldHaveSingleItem();
        outbox.Items[0].Type.ShouldBe("SettlementBatchClosed");
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow { get; } = new(2026, 12, 31, 18, 0, 0, TimeSpan.Zero);
    }

    private sealed class InMemoryUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
    }

    private sealed class InMemoryBatchRepository : IBatchRepository
    {
        private readonly List<SettlementBatch> _items = [];

        public Task AddAsync(SettlementBatch batch, CancellationToken cancellationToken = default)
        {
            _items.Add(batch);
            return Task.CompletedTask;
        }

        public Task AddInstructionAsync(SettlementInstruction instruction, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<SettlementBatch?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

        public Task<SettlementBatch?> GetOpenByDateAsync(DateOnly date, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(x => x.SettlementDate == date && x.Status == BatchStatus.Open));
    }

    private sealed class InMemoryOutboxStore : IOutboxStore
    {
        public List<OutboxMessage> Items { get; } = [];

        public Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default)
        {
            Items.Add(message);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<OutboxMessage>> ListPendingAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<OutboxMessage>>(Items.Where(x => x.ProcessedAt is null).ToList());
    }
}
