namespace Shared.Jobs.Contracts;

// Implemented by a module for each kind of one-off job it schedules, and registered in its AddXxxModule.
public interface IJobHandler
{
    string Kind { get; }

    Task ExecuteAsync(Guid subjectId);
}
