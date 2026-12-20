using Payment.Application.Discounting;

namespace Payment.Application.Discounts;

public interface IDiscountReadRepository
{
    Task<IReadOnlyList<DiscountReadItemDto>> GetByOwnerAsync(Guid ownerId);
}
