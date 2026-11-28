using System;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// Follows a filter method (e.g. <c>HasNameMatching(..)</c>): <see cref="ChainBase{T}.And"/> adds
    /// another filter, <see cref="Should"/> switches to the assertions.
    /// </summary>
    internal abstract class FilterChainBase<TFilter, TAssertion, T>
        : ChainBase<TFilter>,
          IFilterChain<TFilter, TAssertion>
    {
        private readonly Func<IItemSet<T>, bool, TAssertion> _createAssertion;
        private readonly IItemSet<T> _items;
        private readonly bool _negateAssertion;

        protected FilterChainBase(TFilter filter, IItemSet<T> items, bool negateAssertion,
            Func<IItemSet<T>, bool, TAssertion> createAssertion)
            : base(filter)
        {
            _items = items;
            _negateAssertion = negateAssertion;
            _createAssertion = createAssertion;
        }

        public TAssertion Should()
        {
            PredicateString.Add("should");
            _items.Materialize();
            if (!_items.FilteredItems.Any())
                PredicateString.Add("WARNING! No matches ******");
            return _createAssertion(_items, _negateAssertion);
        }
    }
}
