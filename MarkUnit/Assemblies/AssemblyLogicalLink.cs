using System;

namespace MarkUnit.Assemblies
{
    internal class AssemblyLogicalLink
        : AssertionChain<IAssemblyTestCondition>,
          IAssemblyRule
    {
        public AssemblyLogicalLink(IAssemblyTestCondition assertion, Action check)
            : base(assertion, check) { }
    }
}
