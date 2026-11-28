using System;
using System.Linq.Expressions;

namespace MarkUnit.Assemblies
{
    public interface IAssemblyAssertion
    {
        IAssemblyAssertion Not();
        IAssemblyAssertionChain ReferenceAssembliesMatching(string pattern);
        IAssemblyAssertionChain ReferenceAssembliesMatching(Expression<Predicate<IAssemblyInfo>> assemblyFilterExpression);
        IAssemblyAssertionChain ReferenceAssembly(string name);
        IAssemblyAssertionChain HaveName(Expression<Predicate<string>> nameFilterExpression);
    }
}
