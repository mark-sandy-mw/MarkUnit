using System;
using System.Linq;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    internal class AssemblyInfo : IAssemblyInfo
    {
        public AssemblyInfo(Assembly assembly) : this(new AssemblyWrapper(assembly))
        {
        }

        public AssemblyInfo(IAssembly assembly)
        {
            Name = assembly.FullName.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            Reflected = assembly;
        }

        public string Name { get; }

        public IAssembly Reflected { get; }

        /// <summary>Set once by <see cref="AssemblyLoader"/> after the referenced assemblies are loaded.</summary>
        public IAssemblyInfo[] ReferencedAssemblies { get; set; } = new IAssemblyInfo[0];
    }
}
