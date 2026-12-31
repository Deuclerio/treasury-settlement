using TreasurySettlement.Domain.Entities;

namespace TreasurySettlement.Application.Abstractions;

public interface IBatchRepository
{
    Task AddAsync(SettlementBatch batch, CancellationToken cancellationToken = default);
    Task AddInstructionAsync(SettlementInstruction instruction, CancellationToken cancellationToken = default);
    Task<SettlementBatch?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SettlementBatch?> GetOpenByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
}
