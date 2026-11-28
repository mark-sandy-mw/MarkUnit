using System.Collections.Generic;
using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    internal interface IClassLoader
    {
        IEnumerable<IClassInfo> LoadFromAssemblies(IItemSet<IAssemblyInfo> assemblies);
    }
}
