namespace MarkUnit.Assemblies
{
    /// <summary>An assembly of the solution (or one it references), as seen by the rules.</summary>
    public interface IAssemblyInfo : INamedComponent
    {
        /// <summary>The reflection-only loaded assembly; <c>Reflected.Native</c> is the <see cref="System.Reflection.Assembly"/>.</summary>
        IAssembly Reflected { get; }

        IAssemblyInfo[] ReferencedAssemblies { get; }
    }
}
