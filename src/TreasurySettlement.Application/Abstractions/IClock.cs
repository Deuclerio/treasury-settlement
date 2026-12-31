namespace TreasurySettlement.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
