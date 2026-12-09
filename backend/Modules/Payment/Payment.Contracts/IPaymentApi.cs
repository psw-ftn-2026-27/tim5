namespace Payment.Contracts;

public interface IPaymentApi
{
    Task ListProductAsync(Guid entityId, string name, Guid ownerId, int price);

    Task ArchiveProductAsync(Guid entityId);

    Task<IReadOnlyDictionary<Guid, int>> GetTourPricesAsync(IReadOnlyCollection<Guid> tourIds);

    Task<IReadOnlyDictionary<Guid, TourPriceDto>> GetTourPriceDetailsAsync(IReadOnlyCollection<Guid> tourIds);

    Task<bool> HasPurchasedAsync(Guid touristId, Guid tourId);
}
