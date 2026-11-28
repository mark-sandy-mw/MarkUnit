using System;
using System.Linq.Expressions;

namespace MarkUnit.Assemblies
{
    internal class AssemblyFilter
        : FilterBase<IAssemblyInfo, IAssemblyFilter, IAssemblyAssertion, IAssemblyFilterChain>,
          IAssemblyFilter
    {
        public AssemblyFilter(IItemSet<IAssemblyInfo> assemblies, bool negateAssertion)
            : base(assemblies)
        {
            Chain = new AssemblyFilterChain(this, assemblies, negateAssertion);
        }

        public IAssemblyFilterChain HasName(Expression<Predicate<string>> nameFilter)
        {
            PredicateString.Add($"has name matching {nameFilter}");
            return InnerHasName(nameFilter.Compile());
        }

        public IAssemblyFilterChain HasNameMatching(string pattern)
        {
            PredicateString.Add($"has name matching '{pattern}'");
            return InnerHasName(n => n.Matches(pattern));
        }

        private IAssemblyFilterChain InnerHasName(Predicate<string> nameFilter)
        {
            return AppendCondition(a => nameFilter(a.Name));
        }
    }
}
