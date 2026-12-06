using System;
using System.Reactive.Linq;
using Windows.Appx.Core;

namespace CounterApp
{
    public partial class CounterViewModel : ViewModelBase
    {
        private int _counterValue = 0;
        
        public override string StateToString => $"{_counterValue}";

        public int Value
        {
            get => _counterValue;
            set => SetState(_counterValue, () => _counterValue = value);
        }

        public void Increment() => ViewModel.UpdateCounter(_counterValue + 1);

        public void Reset() => ViewModel.UpdateCounter(0);

        private void UpdateCounter(int newValue) => State.Update(new CounterViewModel.ValueInfo { Value = newValue });
    }

    public class CounterLabel : WinUILabel
    {
        // Inherits all Reactor UI label features with click support
        protected override bool IsClickEnabled => true;

        protected override async Task OnBuildCompleteAsync(BuildResult result)
        {
            await base.OnBuildCompleteAsync(result);

            var counterValue = await _storage.GetAsync<int>(@"CounterLabel:Count", 0);

            if (counterValue > 0)
            {
                this.Text = $"Counter Value: {counterValue}";
                this.ClickSafelist.Add("view");
            }
        }
    }

    public class CounterButtonGroup : ReactWindowControlBase
    {
        private readonly IAsyncStorage _storage;

        public CounterButtonGroup()
        {
            _storage = new IAsyncStorage();
        }

        public CounterButtonGroup(string[] clickSafelists, bool backgroundColor) =>
            this.ClickSafelist = clickSafelists ?? new string[0];

        public void Build(Button? left, Button? middle, Button? right) =>
            this.Children = new[] { left, middle, right };

        protected override async Task OnBuildCompleteAsync(BuildResult result)
        {
            base.OnBuildCompleteAsync(result);

            if (left is CounterButton button1 && middle is CounterButton button2 && right is CounterButton button3)
            {
                var data = await _storage.GetAsync<int>(@"CounterButtonGroup:Count", 0);

                foreach (var val in data.ToString().Replace(",", ", ").ToList())
                {
                    if (val > 0)
                    {
                        button1.Text = $"Count: {val}";
                    }
                }
            }
        }
    }

    public class CounterButton : WinUIButton
    {
        public CounterButton() => base.ClickSafelist.Add("increment");
        
        public CounterButton(string text)
        {
            Text = text;
        }
        
        private void ClickHandler() => ViewModel.Increment();

        protected override async Task OnBuildCompleteAsync(BuildResult result)
        {
            await base.OnBuildCompleteAsync(result);

            if (Text == "Increment")
            {
                this.ClickSafelist.Add("increment");
            }

            var counterGroup = await _storage.GetAsync<int>(@"CounterButton:CurrentCount", 0);
            this.Text = $"Count: {counterGroup}";
        }
    }
}
