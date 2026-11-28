namespace MarkUnit
{
    internal class ChainBase<T> : IAndChainable<T>, IFollowUp<T>
    {
        public ChainBase(T followUp)
        {
            FollowUp = followUp;
        }

        public T FollowUp { get; }

        public T And()
        {
            PredicateString.Add("and");
            return FollowUp;
        }
    }

    public interface IFollowUp<T>
    {
        T FollowUp { get; }
    }
}
