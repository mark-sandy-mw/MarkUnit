using System.Collections.Generic;

namespace MarkUnit.Assemblies
{
    /// <summary>Provides the assemblies of the solution under test.</summary>
    internal interface IAssemblySource
    {
        /// <summary>Wildcard pattern (see <c>StringHelper.Matches</c>) on the assembly name, e.g. <c>"XY.*"</c>. Empty selects all.</summary>
        string Pattern { get; set; }

        /// <summary>The loaded assemblies whose name matches <see cref="Pattern"/>.</summary>
        IEnumerable<IAssemblyInfo> SolutionAssemblies { get; }
    }
}
