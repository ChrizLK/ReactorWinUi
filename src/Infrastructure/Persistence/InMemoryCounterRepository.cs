using CounterApp.Domain.Entities;
using CounterApp.Domain.Interfaces;

namespace CounterApp.Infrastructure.Persistence
{
    /// <summary>
    /// In-memory implementation of ICounterRepository.
    /// Swap this for a file or database implementation without touching Domain or Application.
    /// </summary>
    public class InMemoryCounterRepository : ICounterRepository
    {
        private Counter _counter = new Counter();

        public Task<Counter> GetAsync() => Task.FromResult(_counter);

        public Task SaveAsync(Counter counter)
        {
            _counter = counter;
            return Task.CompletedTask;
        }
    }
}
