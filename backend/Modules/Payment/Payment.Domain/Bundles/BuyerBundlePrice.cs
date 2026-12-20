namespace Payment.Domain.Bundles;

public sealed record BuyerBundlePrice
{
    public int BasePrice { get; }
    public int OwnedDeduction { get; }
    public int FinalPrice => Math.Max(0, BasePrice - OwnedDeduction);

    public BuyerBundlePrice(int basePrice, int ownedDeduction)
    {
        BasePrice = basePrice;
        OwnedDeduction = ownedDeduction;
    }
}
