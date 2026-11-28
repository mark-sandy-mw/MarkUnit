using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    public interface IInterfaceAssertion 
    {
        IInterfaceAssertionChain HasName(Expression<Predicate<string>> nameFilterExpression);
        IInterfaceAssertionChain HasNameMatching(string pattern);
        IInterfaceAssertionChain HasMatchingClassName();
        IInterfaceAssertionChain MatchesClassName(string regExPatternOnClass, string matchingInterfaceRegEx);
        IInterfaceAssertionChain ImplementsInterface<TInterface>();
        IInterfaceAssertionChain Is(Expression<Predicate<Type>> typeExpressionExpression);
        IInterfaceAssertionChain IsDeclaredInAssembly(Expression<Predicate<Assembly>> predicateExpression);
        IInterfaceAssertionChain IsDeclaredInAssemblyMatching(string pattern);

        IInterfaceAssertionChain HasMatchingName(Expression<Func<Type, string>> typeFilterExpression);
    }
}