using Shared.Domain;

namespace Payment.Domain.PlatformCommissions;

public sealed class PlatformCommission : AggregateRoot
{
    private const int DefaultRate = 20;

    public CommissionPercentage Rate { get; private set; } = null!;
    public DateTime? EffectiveFrom { get; private set; }

    private PlatformCommission() { }

    private PlatformCommission(CommissionPercentage rate) : base(Guid.NewGuid())
    {
        Rate = rate;
        EffectiveFrom = null;
    }

    public static PlatformCommission CreateDefault()
    {
        return new PlatformCommission(new CommissionPercentage(DefaultRate));
    }

    public void ChangeRate(CommissionPercentage rate, DateTime now)
    {
        Rate = rate;
        EffectiveFrom = now;
    }
}
