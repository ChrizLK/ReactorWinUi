using CounterApp.Domain.Interfaces;

namespace CounterApp.Application.UseCases
{
    /// <summary>
    /// Orchestrates the reset operation.
    /// </summary>
    public class ResetCounterUseCase
    {
        private readonly ICounterRepository _repository;

        public ResetCounterUseCase(ICounterRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync()
        {
            var counter = await _repository.GetAsync();
            counter.Reset();
            await _repository.SaveAsync(counter);
        }
    }
}
