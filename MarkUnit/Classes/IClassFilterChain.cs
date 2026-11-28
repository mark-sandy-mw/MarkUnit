namespace MarkUnit.Classes
{
    public interface IClassFilterChain : IFilterChain<IClassFilter, IClassAssertion> , IFollowUp<IClassFilter>{ }
}
