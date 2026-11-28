using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    /// <summary>
    /// Filters after <c>That()</c>/<c>Which()</c>. Naming: <c>X(Expression)</c> takes a predicate,
    /// <c>XMatching(string)</c> a <c>*</c> wildcard pattern, <c>XNamed(string)</c> an exact name.
    /// </summary>
    public interface IClassFilter : INegatable<IClassFilter>
    {
        IClassFilterChain HasAttribute<TAttribute>()
            where TAttribute : Attribute;

        IClassFilterChain HasName(Expression<Predicate<string>> nameFilter);
        IClassFilterChain HasNameMatching(string pattern);
        IClassFilterChain ImplementsInterface<TInterface>();
        IClassFilterChain ImplementsInterfaceMatching(string pattern);
        IClassFilterChain Is(Expression<Predicate<Type>> typeFilter);
        IClassFilterChain IsDeclaredInAssembly(Expression<Predicate<Assembly>> assemblyFilter);
        IClassFilterChain IsDeclaredInAssemblyMatching(string pattern);
        IClassFilterChain IsDeclaredInAssemblyNamed(string name);
        IClassFilterChain IsDeclaredInNamespaceMatching(string pattern);

        IClassFilterChain IsDerivedFrom<TClass>()
            where TClass : class;
    }
}
