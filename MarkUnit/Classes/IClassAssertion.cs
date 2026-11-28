using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    public interface IClassAssertion
    {
        IClassAssertionChain HaveName(Expression<Predicate<string>> nameFunc);
        IClassAssertionChain HaveNameMatching(string pattern);
        IClassAssertionChain ImplementInterface<T>();

        IInterfaceSubject ImplementInterface();
        IClassAssertionChain ImplementInterfaceMatching(string pattern);
        IClassAssertion Not();

        IClassAssertionChain ReferenceNamespacesMatching(string pattern);
        IClassAssertionChain UsesClassMatching(string regExOnClassName, string regExreplace);
        IClassAssertionChain BeInAssembly(Expression<Predicate<Assembly>> assemblyFilterExpression);
        IClassAssertionChain BeInAssemblyMatching(string pattern);
        IClassAssertionChain BeDeclaredInNamespaceMatching(string pattern);
        IClassAssertionChain Be(Expression<Predicate<Type>> typeFilterExpression);
    }
}
