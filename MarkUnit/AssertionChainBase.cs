using System;

namespace MarkUnit
{
    /// <summary>
    /// Follows an assertion method (e.g. <c>HaveNameMatching(..)</c>): <see cref="ChainBase{T}.And"/> adds
    /// another assertion, <see cref="Check"/> evaluates the whole rule.
    /// </summary>
    internal class AssertionChainBase<TAssertion> : ChainBase<TAssertion>, ICheckable
    {
        private readonly Action _check;

        public AssertionChainBase(TAssertion assertion, Action check)
            : base(assertion)
        {
            _check = check;
        }

        public void Check()
        {
            _check();
        }
    }
}
