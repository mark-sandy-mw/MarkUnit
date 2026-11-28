using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    public interface IClassFilter : INegatable<IClassFilter>
    {
        IClassFilterChain HasAttribute<TAttribute>()
            where TAttribute : Attribute;

        IClassFilterChain HasName(Expression<Predicate<string>> nameFilter);
        IClassFilterChain HasNameMatching(string pattern);
        IClassFilterChain ImplementsInterface<TInterface>();
        IClassFilterChain ImplementsInterfaceMatching(string pattern);
        IClassFilterChain Is(Expression<Predicate<Type>> typeExpression);
        IClassFilterChain IsDeclaredInAssembly(string name);
        IClassFilterChain IsDeclaredInAssembly(Expression<Predicate<Assembly>> predicate);
        IClassFilterChain IsDeclaredInAssemblyMatching(string pattern);

        IClassFilterChain IsDerivedFrom<TClass>()
            where TClass : class;
    }
}
