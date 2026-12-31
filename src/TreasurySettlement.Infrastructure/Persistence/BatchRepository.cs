using Microsoft.EntityFrameworkCore;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Domain.Entities;
using TreasurySettlement.Domain.Enums;

namespace TreasurySettlement.Infrastructure.Persistence;

public sealed class BatchRepository : IBatchRepository
{
    private readonly TreasurySettlementDbContext _db;

    public BatchRepository(TreasurySettlementDbContext db) => _db = db;

    public Task AddAsync(SettlementBatch batch, CancellationToken cancellationToken = default) =>
        _db.Batches.AddAsync(batch, cancellationToken).AsTask();

    public Task AddInstructionAsync(SettlementInstruction instruction, CancellationToken cancellationToken = default) =>
        _db.Instructions.AddAsync(instruction, cancellationToken).AsTask();

    public Task<SettlementBatch?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Batches.Include(x => x.Instructions).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<SettlementBatch?> GetOpenByDateAsync(DateOnly date, CancellationToken cancellationToken = default) =>
        _db.Batches.Include(x => x.Instructions)
            .FirstOrDefaultAsync(x => x.SettlementDate == date && x.Status == BatchStatus.Open, cancellationToken);
}
