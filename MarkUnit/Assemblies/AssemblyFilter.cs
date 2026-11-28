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
            PredicateString.Add($"has a name matching {nameFilter}");
            var predicate = nameFilter.Compile();
            return AppendCondition(a => predicate(a.Name));
        }

        public IAssemblyFilterChain HasNameMatching(string pattern)
        {
            PredicateString.Add($"has a name matching '{pattern}'");
            return AppendCondition(a => a.Name.Matches(pattern));
        }
    }
}
