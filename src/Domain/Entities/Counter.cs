namespace CounterApp.Domain.Entities
{
    /// <summary>
    /// Core business entity — holds counter state and enforces domain rules.
    /// </summary>
    public class Counter
    {
        public int Value { get; private set; }

        public Counter(int initialValue = 0)
        {
            if (initialValue < 0)
                throw new ArgumentOutOfRangeException(nameof(initialValue), "Counter value cannot be negative.");

            Value = initialValue;
        }

        public void Increment() => Value++;

        public void Reset() => Value = 0;
    }
}
