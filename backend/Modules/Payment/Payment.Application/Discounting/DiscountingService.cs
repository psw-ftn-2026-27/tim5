using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Application.Shopping;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Payment.Application.Discounting;

public sealed class DiscountingService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly DiscountOverlap _discountOverlap;
    private readonly IJobScheduler _jobScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountingService(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        DiscountOverlap discountOverlap,
        IJobScheduler jobScheduler,
        IUnitOfWork unitOfWork)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _discountOverlap = discountOverlap;
        _jobScheduler = jobScheduler;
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
        await ScheduleStartAndEndAsync(discount);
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

        await ScheduleStartAndEndAsync(discount);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId, ownerId);

        discount.EnsureCanBeDeleted(Today());
        _discountRepository.Remove(discount);
        await _jobScheduler.CancelJobAsync(DiscountStartJobHandler.JobKind, discount.Id);
        await _jobScheduler.CancelJobAsync(DiscountEndJobHandler.JobKind, discount.Id);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EndDiscountEarlyAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId, ownerId);

        var now = DateTime.UtcNow;
        discount.EndEarly(now);
        await _jobScheduler.ScheduleJobAsync(DiscountEndJobHandler.JobKind, discount.Id, now);

        await _unitOfWork.SaveChangesAsync();
    }

    // The start job runs at the beginning of the first day, and the end job at the beginning
    // of the day after the last one, when the discount is no longer active.
    private async Task ScheduleStartAndEndAsync(Discount discount)
    {
        var startsAt = discount.Period.StartDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var endsAt = discount.Period.EndDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        await _jobScheduler.ScheduleJobAsync(DiscountStartJobHandler.JobKind, discount.Id, startsAt);
        await _jobScheduler.ScheduleJobAsync(DiscountEndJobHandler.JobKind, discount.Id, endsAt);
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
