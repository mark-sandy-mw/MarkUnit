using System;
using System.Collections.Generic;
using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    /// <summary>A class of the solution, as seen by the rules.</summary>
    public interface IClassInfo : INamedComponent
    {
        Type ClassType { get; }
        IAssemblyInfo Assembly { get; }
        string Namespace { get; }
        IEnumerable<IClassInfo> ReferencedClasses { get; }
        IEnumerable<string> ReferencedNamespaces { get; }
        void AddReferencedClass(IClassInfo referencedClass);
    }
}
