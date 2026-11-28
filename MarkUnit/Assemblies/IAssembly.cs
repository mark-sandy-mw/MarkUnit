using System;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    /// <summary>Mockable view of a <see cref="System.Reflection.Assembly"/>.</summary>
    public interface IAssembly
    {
        /// <summary>The wrapped <see cref="System.Reflection.Assembly"/>.</summary>
        Assembly Native { get; }
        string FullName { get; }
        string Location { get; }
        Type[] GetTypes();
        AssemblyName[] GetReferencedAssemblies();
    }
}
