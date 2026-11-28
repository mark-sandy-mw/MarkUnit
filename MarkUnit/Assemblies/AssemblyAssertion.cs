using System;
using System.Linq;
using System.Linq.Expressions;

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

        public IAssemblyAssertionChain HaveName(Expression<Predicate<string>> nameFilter)
        {
            PredicateString.Add($"have a name matching {nameFilter}");
            var predicate = nameFilter.Compile();
            return AppendCondition(a => predicate(a.Name));
        }

        public IAssemblyAssertionChain ReferenceAssemblies(Expression<Predicate<IAssemblyInfo>> assemblyFilter)
        {
            PredicateString.Add($"reference assemblies matching {assemblyFilter}");
            var predicate = assemblyFilter.Compile();
            return AppendCondition(a => a.ReferencedAssemblies.Any(r => predicate(r)));
        }

        public IAssemblyAssertionChain ReferenceAssembliesMatching(string pattern)
        {
            PredicateString.Add($"reference assemblies matching '{pattern}'");
            return AppendCondition(a => a.ReferencedAssemblies.Any(r => r.Name.Matches(pattern)));
        }

        public IAssemblyAssertionChain ReferenceAssemblyNamed(string name)
        {
            PredicateString.Add($"reference an assembly named '{name}'");
            return AppendCondition(a => a.ReferencedAssemblies.Any(r => r.Name == name));
        }
    }
}
