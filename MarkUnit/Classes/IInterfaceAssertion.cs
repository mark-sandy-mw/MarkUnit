using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    /// <summary>
    /// Assertions on the interfaces of a class, after <c>Should().ImplementInterface().That()</c>: at least one
    /// implemented interface must satisfy them. Naming as in <see cref="IClassFilter"/>.
    /// </summary>
    public interface IInterfaceAssertion
    {
        IInterfaceAssertionChain HasName(Expression<Predicate<string>> nameFilter);
        IInterfaceAssertionChain HasNameMatching(string pattern);

        /// <summary>The interface is named like the class with an <c>I</c> prefix (<c>MyClass</c> implements <c>IMyClass</c>).</summary>
        IInterfaceAssertionChain HasNameBasedOnClassName();

        /// <summary>The interface name matches the wildcard pattern computed from the class type.</summary>
        IInterfaceAssertionChain HasNameBasedOnClassName(Expression<Func<Type, string>> patternFromClass);

        /// <summary>The interface name matches <c>Regex.Replace(className, classNamePattern, replacement)</c>.</summary>
        IInterfaceAssertionChain HasNameBasedOnClassName(string classNamePattern, string replacement);

        IInterfaceAssertionChain ImplementsInterface<TInterface>();
        IInterfaceAssertionChain Is(Expression<Predicate<Type>> typeFilter);
        IInterfaceAssertionChain IsDeclaredInAssembly(Expression<Predicate<Assembly>> assemblyFilter);
        IInterfaceAssertionChain IsDeclaredInAssemblyMatching(string pattern);
    }
}
