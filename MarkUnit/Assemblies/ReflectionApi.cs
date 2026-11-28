using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    internal class ReflectionApi : IReflectionApi
    {
        private Func<object, ResolveEventArgs, Assembly> _eventHandler;

        public IAssembly LoadFrom(string fullPathName)
        {
            return new AssemblyWrapper(Assembly.ReflectionOnlyLoadFrom(fullPathName));
        }

        public IAssembly LoadFromAssemblyName(string assemblyName)
        {
            return new AssemblyWrapper(Assembly.Load(new AssemblyName(assemblyName)));
        }

        public IAssembly Load(string assemblyName)
        {
            return new AssemblyWrapper(Assembly.ReflectionOnlyLoad(assemblyName));
        }

        public void EnableReflectionOnlyLoad(Func<object, ResolveEventArgs, Assembly> eventhandler)
        {
            _eventHandler = eventhandler;
            AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += CurrentDomain_AssemblyResolve;
        }

        public void DisableReflectionOnlyLoad()
        {
            AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve -= CurrentDomain_AssemblyResolve;
        }

        public string GetAssemblyNameInDirectory(string path, string filename)
        {
            return Directory.EnumerateFiles(path).FirstOrDefault(n => IsAssemblyFileOf(n, filename));
        }

        public bool FileExists(string filename)
        {
            return !string.IsNullOrEmpty(filename) && File.Exists(filename);
        }

        private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            return _eventHandler(sender, args);
        }

        private static bool IsAssemblyFileOf(string filename, string assemblyName)
        {
            var file = Path.GetFileName(filename);
            return string.Equals(file, assemblyName + ".dll", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(file, assemblyName + ".exe", StringComparison.OrdinalIgnoreCase);
        }
    }
}
