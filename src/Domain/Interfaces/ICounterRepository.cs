using CounterApp.Domain.Entities;

namespace CounterApp.Domain.Interfaces
{
    /// <summary>
    /// Repository contract defined in Domain — no infrastructure dependency.
    /// </summary>
    public interface ICounterRepository
    {
        Task<Counter> GetAsync();
        Task SaveAsync(Counter counter);
    }
}
