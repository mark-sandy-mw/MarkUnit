using System;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    public interface IAssembly
    {
        /// <summary>The wrapped <see cref="System.Reflection.Assembly"/>.</summary>
        Assembly Native { get; }
        string FullName { get; }
        string Location { get; }
        Type[] GetTypes();
        AssemblyName[] GetReferencedAssemblies();
    }

    class AssemblyWrapper : IAssembly
    {
        public AssemblyWrapper(Assembly assembly)
        {
            Native = assembly;
        }

        public Assembly Native { get; }
        public string FullName => Native.FullName;
        public string Location => Native.Location;
        public Type[] GetTypes()
        {
            return Native.GetTypes();
        }

        public AssemblyName[] GetReferencedAssemblies()
        {
            return Native.GetReferencedAssemblies();
        }
    }
}