using Microsoft.EntityFrameworkCore;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Domain.Entities;

namespace TreasurySettlement.Infrastructure.Persistence;

public sealed class OutboxStore : IOutboxStore
{
    private readonly TreasurySettlementDbContext _db;

    public OutboxStore(TreasurySettlementDbContext db) => _db = db;

    public Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default) =>
        _db.OutboxMessages.AddAsync(message, cancellationToken).AsTask();

    public async Task<IReadOnlyList<OutboxMessage>> ListPendingAsync(CancellationToken cancellationToken = default) =>
        await _db.OutboxMessages.Where(x => x.ProcessedAt == null).OrderBy(x => x.OccurredAt).ToListAsync(cancellationToken);
}
