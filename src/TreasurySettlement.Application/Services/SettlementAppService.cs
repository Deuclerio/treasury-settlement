using System.Text.Json;
using FluentValidation;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Application.Contracts;
using TreasurySettlement.Domain.Entities;
using TreasurySettlement.Domain.Exceptions;

namespace TreasurySettlement.Application.Services;

public sealed class SettlementAppService
{
    private readonly IBatchRepository _batches;
    private readonly IOutboxStore _outbox;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly IValidator<AddInstructionRequest> _validator;

    public SettlementAppService(
        IBatchRepository batches,
        IOutboxStore outbox,
        IUnitOfWork unitOfWork,
        IClock clock,
        IValidator<AddInstructionRequest> validator)
    {
        _batches = batches;
        _outbox = outbox;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _validator = validator;
    }

    public async Task<BatchResponse> OpenAsync(OpenBatchRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _batches.GetOpenByDateAsync(request.SettlementDate, cancellationToken);
        if (existing is not null)
        {
            return Map(existing);
        }

        var batch = SettlementBatch.Open(request.SettlementDate, _clock.UtcNow);
        await _batches.AddAsync(batch, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(batch);
    }

    public async Task<BatchResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var batch = await RequireBatch(id, cancellationToken);
        return Map(batch);
    }

    public async Task<BatchResponse> AddInstructionAsync(
        Guid batchId,
        AddInstructionRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var batch = await RequireBatch(batchId, cancellationToken);
        var instruction = batch.AddInstruction(request.ExternalId, request.DebtorIspb, request.CreditorIspb, request.Amount, _clock.UtcNow);
        await _batches.AddInstructionAsync(instruction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(batch);
    }

    public async Task<BatchResponse> CloseAsync(Guid batchId, CancellationToken cancellationToken = default)
    {
        var batch = await RequireBatch(batchId, cancellationToken);
        batch.Close(_clock.UtcNow);

        var payload = JsonSerializer.Serialize(new
        {
            batch.Id,
            batch.SettlementDate,
            batch.TotalAmount,
            InstructionCount = batch.Instructions.Count
        });

        await _outbox.AddAsync(OutboxMessage.Create("SettlementBatchClosed", payload, _clock.UtcNow), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(batch);
    }

    public async Task<BatchResponse> SettleAsync(Guid batchId, CancellationToken cancellationToken = default)
    {
        var batch = await RequireBatch(batchId, cancellationToken);
        batch.MarkSettled();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(batch);
    }

    private async Task<SettlementBatch> RequireBatch(Guid id, CancellationToken cancellationToken) =>
        await _batches.GetByIdAsync(id, cancellationToken)
        ?? throw new DomainException("Lote não encontrado.");

    private static BatchResponse Map(SettlementBatch batch) =>
        new(
            batch.Id,
            batch.SettlementDate,
            batch.Status,
            batch.TotalAmount,
            batch.Instructions.Count,
            batch.OpenedAt,
            batch.ClosedAt,
            batch.Instructions.Select(i => new InstructionResponse(i.Id, i.ExternalId, i.DebtorIspb, i.CreditorIspb, i.Amount)).ToList());
}
