using System;
using System.Linq.Expressions;

namespace MarkUnit.Assemblies
{
    public interface IAssemblyFilter : INegatable<IAssemblyFilter>
    {
        IAssemblyFilterChain HasName(Expression<Predicate<string>> nameFilter);
        IAssemblyFilterChain HasNameMatching(string pattern);
    }
}
