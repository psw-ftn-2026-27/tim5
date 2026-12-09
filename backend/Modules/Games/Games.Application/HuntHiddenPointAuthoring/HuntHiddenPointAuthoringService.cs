using Games.Application.Quizzes;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;
using Shared.Domain.Images;

namespace Games.Application.HuntHiddenPointAuthoring;

public sealed class HuntHiddenPointAuthoringService
{
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IUploadedImageRepository _imageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public HuntHiddenPointAuthoringService(
        ITreasureHuntRepository huntRepository,
        IUploadedImageRepository imageRepository,
        IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task AddHiddenPointAsync(Guid huntId, Guid challengeId, Guid administratorId, HuntHiddenPointInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);
        var image = await GetImageAsync(dto.ImageId);

        hunt.AddHiddenPoint(challengeId, dto.ImageId, ToLocation(dto.Location));
        image.LinkTo(administratorId);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeHiddenPointAsync(Guid huntId, Guid challengeId, Guid pointId, Guid administratorId, HuntHiddenPointInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);
        // The photo the hidden point already shows is linked; only a newly chosen one still needs linking.
        var imageIsNew = hunt.LocationChallenges
            .Where(challenge => challenge.Id == challengeId)
            .SelectMany(challenge => challenge.HiddenPoints)
            .Any(point => point.Id == pointId && point.ImageId != dto.ImageId);
        var newImage = imageIsNew ? await GetImageAsync(dto.ImageId) : null;

        hunt.ChangeHiddenPoint(challengeId, pointId, dto.ImageId, ToLocation(dto.Location));
        newImage?.LinkTo(administratorId);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveHiddenPointAsync(Guid huntId, Guid challengeId, Guid pointId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.RemoveHiddenPoint(challengeId, pointId);
        await _unitOfWork.SaveChangesAsync();
    }

    private static Location ToLocation(LocationDto dto) => new(dto.Latitude, dto.Longitude);

    private async Task<TreasureHunt> GetHuntAsync(Guid huntId)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }
        return hunt;
    }

    private async Task<UploadedImage> GetImageAsync(Guid imageId)
    {
        var image = await _imageRepository.GetByIdAsync(imageId);
        if (image is null)
        {
            throw new NotFoundException($"Image {imageId} does not exist.");
        }
        return image;
    }
}
