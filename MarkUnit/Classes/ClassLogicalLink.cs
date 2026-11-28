using System;

namespace MarkUnit.Classes
{
    internal class ClassLogicalLink
        : AssertionChain<IClassTestCondition>,
          IClassRule
    {
        public ClassLogicalLink(IClassTestCondition assertion, Action check)
            : base(assertion, check) { }
    }
}
