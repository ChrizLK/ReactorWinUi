using CounterApp.Application.UseCases;

namespace CounterApp.Presentation.ViewModels
{
    /// <summary>
    /// Presentation layer ViewModel — delegates all logic to Application use cases.
    /// </summary>
    public partial class CounterViewModel : ViewModelBase
    {
        private readonly IncrementCounterUseCase _increment;
        private readonly ResetCounterUseCase _reset;

        private int _value = 0;

        public int Value
        {
            get => _value;
            private set => SetState(_value, () => _value = value);
        }

        public override string StateToString => $"{_value}";

        public CounterViewModel(IncrementCounterUseCase increment, ResetCounterUseCase reset)
        {
            _increment = increment;
            _reset = reset;
        }

        public async Task IncrementAsync()
        {
            Value = await _increment.ExecuteAsync();
        }

        public async Task ResetAsync()
        {
            await _reset.ExecuteAsync();
            Value = 0;
        }
    }
}
