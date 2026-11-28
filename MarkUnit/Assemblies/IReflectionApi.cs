using System;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    /// <summary>Wraps the static reflection, file system and AppDomain calls so that the loaders can be tested.</summary>
    internal interface IReflectionApi
    {
        IAssembly LoadFrom(string fullPathName);
        IAssembly LoadFromAssemblyName(string assemblyName);
        IAssembly Load(string assemblyName);
        void EnableReflectionOnlyLoad(Func<object, ResolveEventArgs, Assembly> eventhandler);
        void DisableReflectionOnlyLoad();
        string GetAssemblyNameInDirectory(string path, string filename);
        bool FileExists(string filename);
    }
}
