using AutoMapper;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.QuizAuthoring;
using Games.Application.Quizzes;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.TreasureHuntAuthoring;
using Games.Application.UploadedImages;
using Games.Domain.LocationChallenges;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHunts;

namespace Games.Application;

public sealed class GamesMapperProfile : Profile
{
    public GamesMapperProfile()
    {
        CreateMap<SocialChallenge, SocialChallengeDto>();
        CreateMap<TimeWindow, TimeWindowDto>();
        CreateMap<Quiz, QuizDto>();
        CreateMap<Location, LocationDto>();
        CreateMap<Question, QuestionDto>();
        CreateMap<Answer, AnswerDto>();
        CreateMap<LocationChallenge, LocationChallengeDto>();
        CreateMap<HiddenPoint, HiddenPointDto>()
            .ForCtorParam(nameof(HiddenPointDto.ImageUrl), option => option.MapFrom(point => ImageAddress.For(point.ImageId)));
        CreateMap<TreasureHunt, TreasureHuntDto>();
        CreateMap<HuntQuiz, HuntQuizDto>();
        CreateMap<HuntLocationChallenge, HuntLocationChallengeSummaryDto>();
    }
}
