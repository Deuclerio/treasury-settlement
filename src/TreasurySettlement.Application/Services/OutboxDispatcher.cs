using TreasurySettlement.Application.Abstractions;

namespace TreasurySettlement.Application.Services;

public sealed class OutboxDispatcher
{
    private readonly IOutboxStore _outbox;
    private readonly IEventPublisher _publisher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public OutboxDispatcher(IOutboxStore outbox, IEventPublisher publisher, IUnitOfWork unitOfWork, IClock clock)
    {
        _outbox = outbox;
        _publisher = publisher;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<int> DispatchPendingAsync(CancellationToken cancellationToken = default)
    {
        var pending = await _outbox.ListPendingAsync(cancellationToken);
        foreach (var message in pending)
        {
            await _publisher.PublishAsync(message.Type, message.Payload, cancellationToken);
            message.MarkProcessed(_clock.UtcNow);
        }

        if (pending.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return pending.Count;
    }
}
