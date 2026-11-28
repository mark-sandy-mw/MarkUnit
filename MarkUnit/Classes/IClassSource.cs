using System.Collections.Generic;
using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    /// <summary>Provides the classes of <see cref="Assemblies"/>, with their dependencies analyzed.</summary>
    internal interface IClassSource
    {
        IItemSet<IAssemblyInfo> Assemblies { get; set; }

        IEnumerable<IClassInfo> GetClasses();
    }
}
