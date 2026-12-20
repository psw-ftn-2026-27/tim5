using Exploration.Application.TourExecutions;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Application.UploadedImages;
using Exploration.Domain.TourReviews;
using Exploration.Domain.Tours;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Shared.Domain.Images;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingService
{
    private readonly ITourReviewRepository _reviewRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _executionRepository;
    private readonly IUploadedImageRepository _imageRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly IUnitOfWork _unitOfWork;

    public TourReviewingService(
        ITourReviewRepository reviewRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository executionRepository,
        IUploadedImageRepository imageRepository,
        IPaymentApi paymentApi,
        IUnitOfWork unitOfWork)
    {
        _reviewRepository = reviewRepository;
        _tourRepository = tourRepository;
        _executionRepository = executionRepository;
        _imageRepository = imageRepository;
        _paymentApi = paymentApi;
        _unitOfWork = unitOfWork;
    }

    public async Task WriteAsync(Guid tourId, Guid touristId, WriteReviewDto dto)
    {
        var tour = await GetTourAsync(tourId);
        var imageIds = dto.ImageIds ?? [];
        var images = await GetImagesAsync(imageIds);

        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetByTouristAndTourAsync(touristId, tourId);
        var hasReview = await _reviewRepository.GetByTourAndTouristAsync(tourId, touristId) is not null;

        var review = TourReviewer.Write(touristId, tour, isPurchased, executions, hasReview, new Rating(dto.Rating), dto.Comment, imageIds, DateTime.UtcNow);
        foreach (var image in images)
        {
            image.LinkTo(touristId);
        }

        _reviewRepository.Add(review);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EditAsync(Guid tourId, Guid touristId, EditReviewDto dto)
    {
        var tour = await GetTourAsync(tourId);
        var review = await _reviewRepository.GetByTourAndTouristAsync(tourId, touristId);
        if (review is null)
        {
            throw new NotFoundException($"You have no review of tour {tourId}.");
        }

        var imageIds = dto.ImageIds ?? [];
        // The images the review already shows are linked; only newly chosen ones still need linking.
        var newImages = await GetImagesAsync(imageIds.Except(review.ImageIds).ToList());

        var isPurchased = await _paymentApi.HasPurchasedAsync(touristId, tourId);
        var executions = await _executionRepository.GetByTouristAndTourAsync(touristId, tourId);

        TourReviewer.Edit(review, tour, isPurchased, executions, new Rating(dto.Rating), dto.Comment, imageIds, DateTime.UtcNow);
        foreach (var image in newImages)
        {
            image.LinkTo(touristId);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Tour> GetTourAsync(Guid tourId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        return tour;
    }

    private async Task<List<UploadedImage>> GetImagesAsync(List<Guid> imageIds)
    {
        var images = new List<UploadedImage>();
        foreach (var imageId in imageIds)
        {
            var image = await _imageRepository.GetByIdAsync(imageId);
            if (image is null)
            {
                throw new NotFoundException($"Image {imageId} does not exist.");
            }
            images.Add(image);
        }
        return images;
    }
}
