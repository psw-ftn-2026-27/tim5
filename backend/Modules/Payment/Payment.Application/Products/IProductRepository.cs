using Payment.Domain.Products;

namespace Payment.Application.Products;

public interface IProductRepository
{
    Task<Product?> GetByEntityAsync(Guid entityId);
    Task<List<Product>> GetByEntitiesAsync(IReadOnlyCollection<Guid> entityIds);
    void Add(Product product);
}
