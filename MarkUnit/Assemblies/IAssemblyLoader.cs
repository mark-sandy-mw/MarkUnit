using System.Collections.Generic;

namespace MarkUnit.Assemblies
{
    /// <summary>Loads assemblies reflection-only, together with everything they reference, and caches them.</summary>
    internal interface IAssemblyLoader
    {
        /// <summary>Every assembly loaded so far, including referenced framework and third-party assemblies.</summary>
        IEnumerable<IAssemblyInfo> AllAssemblies { get; }

        /// <summary>Directory searched first when resolving referenced assemblies.</summary>
        string AssemblyPath { get; set; }

        void LoadWithReferences(IAssembly mainAssembly);

        /// <returns>The loaded assembly, or null if the file cannot be loaded.</returns>
        IAssemblyInfo LoadAssembly(string location);

        IAssemblyInfo LoadAssembly(IAssembly assembly);
    }
}
