using System;

namespace MarkUnit.Assemblies
{
    internal class AssemblyAssertionChain
        : AssertionChainBase<IAssemblyAssertion>,
          IAssemblyAssertionChain
    {
        public AssemblyAssertionChain(IAssemblyAssertion assertion, Action check)
            : base(assertion, check) { }
    }
}
