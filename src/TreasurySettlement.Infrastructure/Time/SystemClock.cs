using TreasurySettlement.Application.Abstractions;

namespace TreasurySettlement.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
