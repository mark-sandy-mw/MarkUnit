using System;

namespace MarkUnit
{
    /// <summary>
    /// Base of the filter stage after <c>That()</c>/<c>Which()</c>: each filter method (<c>Has…</c>, <c>Is…</c>,
    /// <c>Implements…</c>) narrows <see cref="Items"/> and returns <see cref="Chain"/>.
    /// </summary>
    /// <typeparam name="T">The filtered item, e.g. <c>IClassInfo</c>.</typeparam>
    /// <typeparam name="TFilter">The public filter interface, e.g. <c>IClassFilter</c>.</typeparam>
    /// <typeparam name="TAssertion">The public assertion interface returned by <c>Should()</c>.</typeparam>
    /// <typeparam name="TFilterChain">The public filter chain interface returned by each filter method.</typeparam>
    internal class FilterBase<T, TFilter, TAssertion, TFilterChain>
        : IAndChainable<TFilter>
        where TFilterChain : IFilterChain<TFilter, TAssertion>
    {
        protected readonly IItemSet<T> Items;

        public FilterBase(IItemSet<T> items)
        {
            Items = items;
        }

        protected TFilterChain Chain { get; set; }

        public TFilter And()
        {
            return Chain.And();
        }

        /// <summary>Negates the next filter condition and stays on the filter stage (without adding "and").</summary>
        public TFilter Not()
        {
            PredicateString.Add("not");
            Items.Negate();
            // Every subclass implements TFilter (e.g. ClassFilter : IClassFilter).
            return (TFilter)(object)this;
        }

        public TAssertion Should()
        {
            return Chain.Should();
        }

        protected TFilterChain AppendCondition(Predicate<T> predicate)
        {
            Items.AppendCondition(predicate);
            return Chain;
        }
    }
}
