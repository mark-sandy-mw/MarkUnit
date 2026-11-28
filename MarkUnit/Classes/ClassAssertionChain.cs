using System;

namespace MarkUnit.Classes
{
    internal class ClassAssertionChain
        : AssertionChainBase<IClassAssertion>,
          IClassAssertionChain
    {
        public ClassAssertionChain(IClassAssertion assertion, Action check)
            : base(assertion, check) { }
    }
}
