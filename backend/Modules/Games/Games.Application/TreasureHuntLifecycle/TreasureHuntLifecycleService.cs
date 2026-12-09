using Games.Application.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntLifecycle;

public sealed class TreasureHuntLifecycleService
{
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TreasureHuntLifecycleService(ITreasureHuntRepository huntRepository, IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task DeleteAsync(Guid huntId)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        hunt.Delete();
        _huntRepository.Remove(hunt);
        await _unitOfWork.SaveChangesAsync();
    }
}
