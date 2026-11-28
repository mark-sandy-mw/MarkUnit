namespace MarkUnit
{
    /// <summary>Shared base of the filter and assertion chains: <see cref="And"/> returns to the previous stage.</summary>
    internal class ChainBase<T> : IAndChainable<T>
    {
        private readonly T _previousStage;

        public ChainBase(T previousStage)
        {
            _previousStage = previousStage;
        }

        public T And()
        {
            PredicateString.Add("and");
            return _previousStage;
        }
    }
}
