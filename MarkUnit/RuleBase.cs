using System;

namespace MarkUnit
{
    internal class RuleBase<T, TAssertion, TLogicalLink>
        : IRule<TAssertion>, ICheckable
        where T : INamedComponent
        where TLogicalLink : IRule<TAssertion>
    {
        internal IAssertionVerifier<T> Verifier { get; }

        protected RuleBase(IAssertionVerifier<T> verifier)
        {
            Verifier = verifier;
        }

        /// <summary>
        /// Creates a verifier that starts with all <paramref name="items"/> and checks the assertions
        /// appended later against them.
        /// </summary>
        protected static IAssertionVerifier<T> CreateVerifier(IFilter<T> items, bool negateAssertion)
        {
            return Instances.CreateAssertionVerifier(items, new Filter<T>(items.FilteredItems), negateAssertion);
        }

        protected TLogicalLink LogicalLink { get; set; }

        protected TLogicalLink AppendCondition(Predicate<T> predicate)
        {
            Verifier.AppendCondition(predicate);
            return LogicalLink;
        }

        public TAssertion Not()
        {
            PredicateString.Add("not");
            Verifier.Negate();
            return LogicalLink.And();
        }

        public void Check()
        {
            Verifier.Verify();
        }

        public TAssertion And()
        {
            return LogicalLink.And();
        }
    }
}