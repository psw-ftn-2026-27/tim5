namespace Exploration.Application.TourExecutions;

// The aggregate's name is qualified because, inside Exploration.Application, the simple name
// TourExecution means the use-case group's namespace.
public interface ITourExecutionRepository
{
    Task<Domain.TourExecutions.TourExecution?> GetByIdAsync(Guid executionId);
    Task<Domain.TourExecutions.TourExecution?> GetActiveByTouristAsync(Guid touristId);
    Task<List<Domain.TourExecutions.TourExecution>> GetByTourAsync(Guid tourId);
    Task<List<Domain.TourExecutions.TourExecution>> GetByTouristAsync(Guid touristId);
    Task<List<Domain.TourExecutions.TourExecution>> GetByTouristAndTourAsync(Guid touristId, Guid tourId);
    void Add(Domain.TourExecutions.TourExecution execution);
}
