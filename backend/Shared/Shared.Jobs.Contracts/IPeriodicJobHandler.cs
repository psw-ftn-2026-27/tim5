namespace Shared.Jobs.Contracts;

// Implemented by a module for each kind of periodic job it defines, and registered in its AddXxxModule.
public interface IPeriodicJobHandler
{
    string Kind { get; }

    Task ExecuteAsync();
}
