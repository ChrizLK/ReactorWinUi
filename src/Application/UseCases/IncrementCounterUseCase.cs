using CounterApp.Domain.Interfaces;

namespace CounterApp.Application.UseCases
{
    /// <summary>
    /// Orchestrates the increment operation — no UI or storage knowledge.
    /// </summary>
    public class IncrementCounterUseCase
    {
        private readonly ICounterRepository _repository;

        public IncrementCounterUseCase(ICounterRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> ExecuteAsync()
        {
            var counter = await _repository.GetAsync();
            counter.Increment();
            await _repository.SaveAsync(counter);
            return counter.Value;
        }
    }
}
