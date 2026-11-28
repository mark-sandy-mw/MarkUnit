using System;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// Follows a filter method (e.g. <c>HasNameMatching(..)</c>): <see cref="LogicalLink{T}.And"/> adds
    /// another filter, <see cref="Should"/> switches to the assertions.
    /// </summary>
    internal abstract class FilterConditionBase<TCondition, TAssertion, T>
        : LogicalLink<TCondition>,
          IFilterConditionChain<TCondition, TAssertion>
    {
        private readonly Func<IFilter<T>, bool, TAssertion> _createAssertion;
        private readonly IFilter<T> _filter;
        private readonly bool _negateAssertion;

        protected FilterConditionBase(TCondition condition, IFilter<T> filter, bool negateAssertion,
            Func<IFilter<T>, bool, TAssertion> createAssertion)
            : base(condition)
        {
            _filter = filter;
            _negateAssertion = negateAssertion;
            _createAssertion = createAssertion;
        }

        public TAssertion Should()
        {
            PredicateString.Add("should");
            _filter.Materialize();
            if (!_filter.FilteredItems.Any())
                PredicateString.Add("WARNING! No matches ******");
            return _createAssertion(_filter, _negateAssertion);
        }
    }
}
