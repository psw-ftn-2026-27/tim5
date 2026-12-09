using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHunts;
using Games.Domain.TreasureHunts;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntLifecycle;

public sealed class TreasureHuntLifecycleService
{
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentApi _paymentApi;

    public TreasureHuntLifecycleService(
        ITreasureHuntRepository huntRepository,
        ITreasureHuntAttemptRepository attemptRepository,
        IUnitOfWork unitOfWork,
        IPaymentApi paymentApi)
    {
        _huntRepository = huntRepository;
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
        _paymentApi = paymentApi;
    }

    // A paid hunt becomes a product in Payment, in Payment's own transaction; a free hunt is not handed over.
    public async Task PublishAsync(Guid huntId, Guid administratorId, PriceDto dto)
    {
        var hunt = await GetHuntAsync(huntId);
        var price = new Price(dto.IsFree, dto.Amount);

        hunt.Publish();
        if (!price.IsFree)
        {
            await _paymentApi.ListProductAsync(hunt.Id, hunt.Name, administratorId, price.Amount);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RetireAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.Retire();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);
        var startedAttempts = await _attemptRepository.GetStartedByHuntAsync(huntId);

        TreasureHuntArchiver.Archive(hunt, startedAttempts);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.Delete();
        _huntRepository.Remove(hunt);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<TreasureHunt> GetHuntAsync(Guid huntId)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        return hunt;
    }
}
