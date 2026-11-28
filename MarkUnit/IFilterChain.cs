namespace MarkUnit
{
    /// <summary>Returned by every filter method: add another filter with <c>And()</c> or start the assertions with <c>Should()</c>.</summary>
    public interface IFilterChain<out TFilter, out TAssertion>
        : IAndChainable<TFilter>
    {
        TAssertion Should();
    }
}
