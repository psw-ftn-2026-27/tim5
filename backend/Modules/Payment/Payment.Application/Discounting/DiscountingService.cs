using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Application.Discounting;

public sealed class DiscountingService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly DiscountOverlap _discountOverlap;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountingService(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        DiscountOverlap discountOverlap,
        IUnitOfWork unitOfWork)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _discountOverlap = discountOverlap;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatedDiscountDto> CreateDiscountAsync(Guid ownerId, SaveDiscountDto dto)
    {
        var products = await GetProductsAsync(dto.ProductIds);

        var discount = new Discount(
            ownerId,
            ToDiscountProducts(products),
            new DiscountPercentage(dto.Percentage),
            new DiscountPeriod(dto.StartDate, dto.EndDate),
            Today());
        var otherDiscounts = await _discountRepository.GetByProductsAsync(discount.ProductIds);
        _discountOverlap.EnsureNoOverlap(discount, products, otherDiscounts);

        _discountRepository.Add(discount);
        await _unitOfWork.SaveChangesAsync();

        return new CreatedDiscountDto(discount.Id);
    }

    public async Task ChangeDiscountAsync(Guid ownerId, Guid discountId, SaveDiscountDto dto)
    {
        var discount = await GetDiscountAsync(discountId, ownerId);
        var products = await GetProductsAsync(dto.ProductIds);

        discount.Change(
            ToDiscountProducts(products),
            new DiscountPercentage(dto.Percentage),
            new DiscountPeriod(dto.StartDate, dto.EndDate),
            Today());
        var otherDiscounts = await _discountRepository.GetByProductsAsync(discount.ProductIds);
        _discountOverlap.EnsureNoOverlap(discount, products, otherDiscounts);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId, ownerId);

        discount.EnsureCanBeDeleted(Today());
        _discountRepository.Remove(discount);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EndDiscountEarlyAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId, ownerId);

        discount.EndEarly(DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Discount> GetDiscountAsync(Guid discountId, Guid ownerId)
    {
        return await _discountRepository.GetByIdForOwnerAsync(discountId, ownerId)
            ?? throw new NotFoundException("The discount does not exist.");
    }

    // A missing product is rejected with the same message as another owner's product,
    // so the author cannot tell the two apart.
    private async Task<List<Product>> GetProductsAsync(IReadOnlyCollection<Guid> productIds)
    {
        var distinctIds = productIds.Distinct().ToList();
        var products = await _productRepository.GetByEntitiesAsync(distinctIds);
        if (products.Count != distinctIds.Count)
        {
            throw new DomainException(Discount.ForeignProductMessage);
        }

        return products;
    }

    private static List<DiscountProduct> ToDiscountProducts(IEnumerable<Product> products)
    {
        return products.Select(product => new DiscountProduct(product.EntityId, product.OwnerId, product.Price)).ToList();
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
