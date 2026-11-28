using System;
using System.Linq.Expressions;

namespace MarkUnit.Assemblies
{
    /// <summary>
    /// Assertions after <c>Should()</c>. Naming: <c>X(Expression)</c> takes a predicate,
    /// <c>XMatching(string)</c> a <c>*</c> wildcard pattern, <c>XNamed(string)</c> an exact name.
    /// </summary>
    public interface IAssemblyAssertion
    {
        IAssemblyAssertion Not();
        IAssemblyAssertionChain HaveName(Expression<Predicate<string>> nameFilter);
        IAssemblyAssertionChain ReferenceAssemblies(Expression<Predicate<IAssemblyInfo>> assemblyFilter);
        IAssemblyAssertionChain ReferenceAssembliesMatching(string pattern);
        IAssemblyAssertionChain ReferenceAssemblyNamed(string name);
    }
}
