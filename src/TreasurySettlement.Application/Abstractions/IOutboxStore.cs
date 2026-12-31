using TreasurySettlement.Domain.Entities;

namespace TreasurySettlement.Application.Abstractions;

public interface IOutboxStore
{
    Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OutboxMessage>> ListPendingAsync(CancellationToken cancellationToken = default);
}
