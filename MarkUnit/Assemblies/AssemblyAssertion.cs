using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace MarkUnit.Assemblies
{
    internal class AssemblyAssertion
        : AssertionBase<IAssemblyInfo, IAssemblyAssertion, IAssemblyAssertionChain>,
          IAssemblyAssertion
    {
        public AssemblyAssertion(IAssertionVerifier<IAssemblyInfo> verifier) : base(verifier)
        {
            Chain = new AssemblyAssertionChain(this, Check);
        }

        public AssemblyAssertion(IItemSet<IAssemblyInfo> items, bool negateAssertion)
            : this(CreateVerifier(items, negateAssertion)) { }
        
        public IAssemblyAssertionChain ReferenceAssembly(string name)
        {
            PredicateString.Add($"reference assembly '{name}'");
            return AppendCondition(r => r.ReferencedAssemblies.Any(x=>x.Name == name));
        }

        public IAssemblyAssertionChain HaveName(Expression<Predicate<string>> nameFilterExpression)
        {
            PredicateString.Add($"have name matching {nameFilterExpression}");
            var nameFilter = nameFilterExpression.Compile();
            return AppendCondition(r => nameFilter(r.Name));
        }

        public IAssemblyAssertionChain ReferenceAssembliesMatching(string pattern)
        {
            PredicateString.Add($"reference assemblies matching '{pattern}'");
            return AppendCondition(r => r.ReferencedAssemblies.Any(x=>x.Name.Matches(pattern)));
        }

        public IAssemblyAssertionChain ReferenceAssembliesMatching(Expression<Predicate<IAssemblyInfo>> assemblyFilterExpression)
        {
            PredicateString.Add($"reference assemblies matching '{assemblyFilterExpression}'");
            var assemblyFilter = assemblyFilterExpression.Compile();
            return AppendCondition(a => a.ReferencedAssemblies.Any(r => assemblyFilter(r)));
        }
    }
}
