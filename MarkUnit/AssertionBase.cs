using System;

namespace MarkUnit
{
    /// <summary>
    /// Base of the assertion stage after <c>Should()</c>: each assertion method (<c>Have…</c>, <c>Be…</c>,
    /// <c>Reference…</c>) appends a condition to <see cref="Verifier"/> and returns <see cref="Chain"/>.
    /// </summary>
    internal abstract class AssertionBase<T, TAssertion, TChain>
        : IAndChainable<TAssertion>, ICheckable
        where T : INamedComponent
        where TChain : IAndChainable<TAssertion>
    {
        internal IAssertionVerifier<T> Verifier { get; }

        protected AssertionBase(IAssertionVerifier<T> verifier)
        {
            Verifier = verifier;
        }

        /// <summary>
        /// Creates a verifier that starts with all <paramref name="items"/> and checks the assertions
        /// appended later against them.
        /// </summary>
        protected static IAssertionVerifier<T> CreateVerifier(IItemSet<T> items, bool negateAssertion)
        {
            return Services.CreateAssertionVerifier(items, new ItemSet<T>(items.FilteredItems), negateAssertion);
        }

        protected TChain Chain { get; set; }

        protected TChain AppendCondition(Predicate<T> predicate)
        {
            Verifier.AppendCondition(predicate);
            return Chain;
        }

        /// <summary>Negates the next assertion and stays on the assertion stage (without adding "and").</summary>
        public TAssertion Not()
        {
            PredicateString.Add("not");
            Verifier.Negate();
            // Every subclass implements TAssertion (e.g. ClassAssertion : IClassAssertion).
            return (TAssertion)(object)this;
        }

        public void Check()
        {
            Verifier.Verify();
        }

        public TAssertion And()
        {
            return Chain.And();
        }
    }
}