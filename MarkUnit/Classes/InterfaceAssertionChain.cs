using System;

namespace MarkUnit.Classes
{
    internal class InterfaceAssertionChain
        : AssertionChainBase<IInterfaceAssertion>,
          IInterfaceAssertionChain
    {
        public InterfaceAssertionChain(IInterfaceAssertion assertion, Action check)
            : base(assertion, check) { }
    }
}
