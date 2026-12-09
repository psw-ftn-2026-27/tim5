using Games.Application.TreasureHunts;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntBrowsing;

public sealed class TreasureHuntBrowsingQueries
{
    private readonly ITreasureHuntReadRepository _huntReadRepository;
    private readonly IPaymentApi _paymentApi;

    public TreasureHuntBrowsingQueries(ITreasureHuntReadRepository huntReadRepository, IPaymentApi paymentApi)
    {
        _huntReadRepository = huntReadRepository;
        _paymentApi = paymentApi;
    }

    // Payment lists only paid hunts, so a hunt without a price there is free.
    public async Task<List<TreasureHuntCardDto>> GetPublishedAsync(Guid userId)
    {
        var hunts = await _huntReadRepository.GetPublishedAsync(userId);
        var prices = await _paymentApi.GetTourPricesAsync(hunts.Select(hunt => hunt.Id).ToList());

        return hunts
            .Select(hunt => new TreasureHuntCardDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.Xp,
                prices.TryGetValue(hunt.Id, out var price) ? price : null,
                hunt.LastAttemptStatus))
            .ToList();
    }

    // The start point is left out for a user who may not play the hunt, so it is not revealed before purchase.
    public async Task<TreasureHuntDetailsDto> GetDetailsAsync(Guid userId, Guid huntId)
    {
        var hunt = await _huntReadRepository.GetOverviewAsync(huntId, userId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var prices = await _paymentApi.GetTourPricesAsync([huntId]);
        int? price = prices.TryGetValue(huntId, out var amount) ? amount : null;
        var canPlay = price is null || await _paymentApi.HasPurchasedAsync(userId, huntId);

        return new TreasureHuntDetailsDto(
            hunt.Id,
            hunt.Name,
            hunt.Description,
            hunt.Xp,
            price,
            canPlay,
            canPlay ? hunt.StartPoint : null,
            hunt.LastAttemptStatus);
    }
}
