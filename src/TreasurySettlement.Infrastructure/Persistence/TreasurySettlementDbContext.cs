using Microsoft.EntityFrameworkCore;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Domain.Entities;

namespace TreasurySettlement.Infrastructure.Persistence;

public sealed class TreasurySettlementDbContext : DbContext, IUnitOfWork
{
    public TreasurySettlementDbContext(DbContextOptions<TreasurySettlementDbContext> options) : base(options)
    {
    }

    public DbSet<SettlementBatch> Batches => Set<SettlementBatch>();
    public DbSet<SettlementInstruction> Instructions => Set<SettlementInstruction>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SettlementBatch>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.SettlementDate, x.Status });
            entity.Ignore(x => x.TotalAmount);
            entity.HasMany(x => x.Instructions)
                .WithOne()
                .HasForeignKey(x => x.BatchId);
            entity.Navigation(x => x.Instructions).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<SettlementInstruction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.BatchId, x.ExternalId }).IsUnique();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.ExternalId).HasMaxLength(80).IsRequired();
            entity.Property(x => x.DebtorIspb).HasMaxLength(8).IsRequired();
            entity.Property(x => x.CreditorIspb).HasMaxLength(8).IsRequired();
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasMaxLength(80).IsRequired();
        });
    }
}
