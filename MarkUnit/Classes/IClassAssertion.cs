using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    /// <summary>
    /// Assertions after <c>Should()</c>. Naming: <c>X(Expression)</c> takes a predicate,
    /// <c>XMatching(string)</c> a <c>*</c> wildcard pattern, <c>XNamed(string)</c> an exact name.
    /// </summary>
    public interface IClassAssertion
    {
        IClassAssertion Not();
        IClassAssertionChain Be(Expression<Predicate<Type>> typeFilter);
        IClassAssertionChain BeDeclaredInAssembly(Expression<Predicate<Assembly>> assemblyFilter);
        IClassAssertionChain BeDeclaredInAssemblyMatching(string pattern);
        IClassAssertionChain BeDeclaredInNamespaceMatching(string pattern);
        IClassAssertionChain HaveName(Expression<Predicate<string>> nameFilter);
        IClassAssertionChain HaveNameMatching(string pattern);
        IClassAssertionChain ImplementInterface<TInterface>();
        IInterfaceSubject ImplementInterface();
        IClassAssertionChain ImplementInterfaceMatching(string pattern);
        IClassAssertionChain ReferenceNamespacesMatching(string pattern);

        /// <summary>
        /// The class uses (references) a class whose name is derived from its own name:
        /// <c>Regex.Replace(className, classNamePattern, replacement)</c> gives a wildcard pattern for the used class,
        /// e.g. <c>UseClassWithNameBasedOnClassName("(.*)Service$", "$1Repository")</c>.
        /// </summary>
        IClassAssertionChain UseClassWithNameBasedOnClassName(string classNamePattern, string replacement);
    }
}
