using Games.Application.Quizzes;
using Games.Application.TreasureHunts;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.HuntChallengeAuthoring;

public sealed class HuntChallengeAuthoringService
{
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;

    public HuntChallengeAuthoringService(ITreasureHuntRepository huntRepository, IUnitOfWork unitOfWork)
    {
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task AddQuizAsync(Guid huntId, HuntQuizInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.AddQuiz(dto.Name, dto.Instructions, ToLocation(dto.Location), CreateQuestions(dto.Questions));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeQuizAsync(Guid huntId, HuntQuizInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.ChangeQuiz(dto.Name, dto.Instructions, ToLocation(dto.Location), CreateQuestions(dto.Questions));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveQuizAsync(Guid huntId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.RemoveQuiz();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AddLocationChallengeAsync(Guid huntId, HuntLocationChallengeInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.AddLocationChallenge(dto.Name, ToLocation(dto.StartLocation));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeLocationChallengeAsync(Guid huntId, Guid challengeId, HuntLocationChallengeInputDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.ChangeLocationChallenge(challengeId, dto.Name, ToLocation(dto.StartLocation));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task MoveLocationChallengeAsync(Guid huntId, Guid challengeId, HuntLocationChallengeMoveDto dto)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.MoveLocationChallenge(challengeId, dto.OrderNumber);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveLocationChallengeAsync(Guid huntId, Guid challengeId)
    {
        var hunt = await GetHuntAsync(huntId);

        hunt.RemoveLocationChallenge(challengeId);
        await _unitOfWork.SaveChangesAsync();
    }

    private static Location ToLocation(LocationDto dto) => new(dto.Latitude, dto.Longitude);

    private static List<Question> CreateQuestions(List<QuestionDto> questions)
    {
        return questions
            .Select(question => new Question(
                question.Text,
                question.Answers.Select(answer => new Answer(answer.Text, answer.IsCorrect)).ToList()))
            .ToList();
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
