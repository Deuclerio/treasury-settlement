namespace TreasurySettlement.Domain.Entities;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    private OutboxMessage()
    {
    }

    public static OutboxMessage Create(string type, string payload, DateTimeOffset now) =>
        new()
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            OccurredAt = now
        };

    public void MarkProcessed(DateTimeOffset now) => ProcessedAt = now;
}
