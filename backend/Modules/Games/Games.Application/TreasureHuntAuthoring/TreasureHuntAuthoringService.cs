using AutoMapper;
using Games.Application.TreasureHunts;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.TreasureHuntAuthoring;

public sealed class TreasureHuntAuthoringService
{
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TreasureHuntAuthoringService(ITreasureHuntRepository huntRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TreasureHuntDto> CreateAsync(TreasureHuntInputDto dto)
    {
        var hunt = new TreasureHunt(dto.Name, dto.Description, dto.Xp);

        _huntRepository.Add(hunt);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TreasureHuntDto>(hunt);
    }

    public async Task UpdateAsync(Guid huntId, TreasureHuntInputDto dto)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        hunt.Update(dto.Name, dto.Description, dto.Xp);
        await _unitOfWork.SaveChangesAsync();
    }
}
