using Payment.Domain.Discounts;

namespace Payment.Application.Discounts;

public interface IDiscountRepository
{
    Task<Discount?> GetByIdForOwnerAsync(Guid id, Guid ownerId);
    Task<List<Discount>> GetByProductsAsync(IReadOnlyCollection<Guid> productIds);
    void Add(Discount discount);
    void Remove(Discount discount);
}
