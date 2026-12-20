using Payment.Domain.Products;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class Discount : AggregateRoot
{
    public const string ForeignProductMessage = "A discount can contain only your own products.";

    public Guid OwnerId { get; private set; }
    private readonly List<Guid> _productIds = [];
    public IReadOnlyList<Guid> ProductIds => _productIds;
    public DiscountPercentage Percentage { get; private set; } = null!;
    public DiscountPeriod Period { get; private set; } = null!;
    public DateTime? EndedEarlyAt { get; private set; }

    private Discount() { }

    public Discount(
        Guid ownerId,
        IReadOnlyList<DiscountProduct> products,
        DiscountPercentage percentage,
        DiscountPeriod period,
        DateOnly today)
        : base(Guid.NewGuid())
    {
        OwnerId = ownerId;
        SetTerms(products, percentage, period, today);
    }

    public DiscountState GetState(DateOnly today) => GetState(Period.StartDate, Period.EndDate, EndedEarlyAt, today);

    public static DiscountState GetState(DateOnly startDate, DateOnly endDate, DateTime? endedEarlyAt, DateOnly today)
    {
        if (endedEarlyAt is not null || today > endDate)
        {
            return DiscountState.Ended;
        }

        return today < startDate ? DiscountState.Scheduled : DiscountState.Active;
    }

    // The price that applies today: discounted while the discount is active, otherwise the full price.
    public static Price GetCurrentPrice(
        Price fullPrice,
        DiscountPercentage percentage,
        DateOnly startDate,
        DateOnly endDate,
        DateTime? endedEarlyAt,
        DateOnly today)
    {
        return GetState(startDate, endDate, endedEarlyAt, today) == DiscountState.Active
            ? percentage.ApplyTo(fullPrice)
            : fullPrice;
    }

    // A discount ended early lasts from its start through the day it was ended, that day included.
    public DateRange GetActualPeriod()
    {
        var end = EndedEarlyAt is DateTime endedEarlyAt ? DateOnly.FromDateTime(endedEarlyAt) : Period.EndDate;
        return new DateRange(Period.StartDate, end);
    }

    public void Change(
        IReadOnlyList<DiscountProduct> products,
        DiscountPercentage percentage,
        DiscountPeriod period,
        DateOnly today)
    {
        if (GetState(today) != DiscountState.Scheduled)
        {
            throw new DomainException("A discount can be changed only before it starts.");
        }

        SetTerms(products, percentage, period, today);
    }

    public void EnsureCanBeDeleted(DateOnly today)
    {
        if (GetState(today) != DiscountState.Scheduled)
        {
            throw new DomainException("A discount can be deleted only before it starts.");
        }
    }

    public void EndEarly(DateTime now)
    {
        if (GetState(DateOnly.FromDateTime(now)) != DiscountState.Active)
        {
            throw new DomainException("Only an active discount can be ended early.");
        }

        EndedEarlyAt = now;
    }

    private void SetTerms(
        IReadOnlyList<DiscountProduct> products,
        DiscountPercentage percentage,
        DiscountPeriod period,
        DateOnly today)
    {
        if (products.Count == 0)
        {
            throw new DomainException("A discount must contain at least one product.");
        }

        if (period.StartDate <= today)
        {
            throw new DomainException("A discount can start tomorrow at the earliest.");
        }

        foreach (var product in products)
        {
            if (product.OwnerId != OwnerId)
            {
                throw new DomainException(ForeignProductMessage);
            }

            if (product.Price.Value == 0)
            {
                throw new DomainException("A free product cannot be discounted.");
            }
        }

        _productIds.Clear();
        _productIds.AddRange(products.Select(product => product.ProductId).Distinct());
        Percentage = percentage;
        Period = period;
    }
}
