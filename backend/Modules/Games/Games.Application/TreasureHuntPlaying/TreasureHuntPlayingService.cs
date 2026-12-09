using Exploration.Contracts;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHunts;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHuntAttempts;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.TreasureHuntPlaying;

public sealed class TreasureHuntPlayingService
{
    private const int MaxExtraMeters = 100;

    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;
    private readonly IJobScheduler _jobScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public TreasureHuntPlayingService(
        ITreasureHuntAttemptRepository attemptRepository,
        ITreasureHuntRepository huntRepository,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi,
        IJobScheduler jobScheduler,
        IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _huntRepository = huntRepository;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
        _jobScheduler = jobScheduler;
        _unitOfWork = unitOfWork;
    }

    public async Task StartAsync(Guid userId, Guid huntId)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException("Set your position in the position simulator before starting a treasure hunt.");
        }

        var canAccess = await CanPlayAsync(userId, huntId);

        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var userAttempts = await _attemptRepository.GetByHuntAndUserAsync(huntId, userId);
        var userPosition = new Location(position.Latitude, position.Longitude);

        var attempt = TreasureHuntStarter.Start(hunt, userAttempts, canAccess, userId, userPosition, DateTime.UtcNow);
        _attemptRepository.Add(attempt);
        await _jobScheduler.ScheduleJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id, attempt.ExpiresAt);
        await _unitOfWork.SaveChangesAsync();
    }

    // An abandoned attempt no longer expires, so its expiry job is cancelled.
    public async Task AbandonAsync(Guid userId, Guid huntId)
    {
        var attempt = await _attemptRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        attempt.Abandon();
        await _jobScheduler.CancelJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    // The expiry job is moved to the attempt's deadline after every submission; a failed one leaves the deadline as it was.
    public async Task<QuizResultDto> SubmitQuizAnswersAsync(Guid userId, Guid huntId, QuizSubmissionDto submission)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var attempt = await _attemptRepository.GetStartedAsync(huntId, userId);
        if (attempt is null)
        {
            throw new NotFoundException("You have no started attempt of this treasure hunt.");
        }

        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;

        var result = HuntQuizSolver.Submit(hunt, attempt, submission.SelectedAnswers, extraMeters, DateTime.UtcNow);
        await _jobScheduler.ScheduleJobAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id, attempt.ExpiresAt);
        await _unitOfWork.SaveChangesAsync();
        return new QuizResultDto(result.CorrectCount, result.QuestionCount, result.IsSolved);
    }

    // A free hunt is never listed in Payment, so it has no price there and needs no purchase.
    private async Task<bool> CanPlayAsync(Guid userId, Guid huntId)
    {
        var prices = await _paymentApi.GetTourPricesAsync([huntId]);
        return !prices.ContainsKey(huntId) || await _paymentApi.HasPurchasedAsync(userId, huntId);
    }
}
