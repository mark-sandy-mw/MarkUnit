using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MarkUnit.Assemblies
{
    internal class AssemblyLoader : IAssemblyLoader
    {
        /// <summary>Wrapped assemblies by full name.</summary>
        private readonly Dictionary<string, IAssemblyInfo> _assemblies = new Dictionary<string, IAssemblyInfo>();

        /// <summary>Loaded reflection assemblies by requested name, full name and location.</summary>
        private readonly Dictionary<string, IAssembly> _loadedAssemblies = new Dictionary<string, IAssembly>();

        private readonly IReflectionApi _reflectionApi;

        public AssemblyLoader(IReflectionApi reflectionApi)
        {
            _reflectionApi = reflectionApi;
            _reflectionApi.EnableReflectionOnlyLoad(ResolveReflectionOnlyAssembly);
        }

        ~AssemblyLoader()
        {
            _reflectionApi.DisableReflectionOnlyLoad();
        }

        public string AssemblyPath { get; set; }

        public IEnumerable<IAssemblyInfo> AllAssemblies => _assemblies.Values;

        public void LoadWithReferences(IAssembly mainAssembly)
        {
            LoadAssembly(mainAssembly.Location);
        }

        public IAssemblyInfo LoadAssembly(string location)
        {
            try
            {
                return LoadAssembly(LoadByLocation(location));
            }
            catch (Exception)
            {
                return null;
            }
        }

        public IAssemblyInfo LoadAssembly(IAssembly assembly)
        {
            if (assembly == null) return null;
            if (_assemblies.TryGetValue(assembly.FullName, out var cached))
                return cached;

            // Register before loading the references, so reference cycles end at the cache.
            var result = new AssemblyInfo(assembly);
            _assemblies.Add(assembly.FullName, result);
            result.ReferencedAssemblies = assembly.GetReferencedAssemblies()
                .Select(LoadReferencedAssembly)
                .Where(a => a != null)
                .ToArray();
            return result;
        }

        private IAssemblyInfo LoadReferencedAssembly(AssemblyName assemblyName)
        {
            try
            {
                if (_assemblies.TryGetValue(assemblyName.FullName, out var result))
                    return result;
                return LoadAssembly(LoadByFullName(assemblyName.FullName));
            }
            catch (Exception)
            {
                return null;
            }
        }

        private Assembly ResolveReflectionOnlyAssembly(object sender, ResolveEventArgs args)
        {
            return LoadByFullName(args.Name)?.Native;
        }

        private IAssembly LoadByLocation(string location)
        {
            if (!_loadedAssemblies.TryGetValue(location, out var assembly))
            {
                assembly = _reflectionApi.LoadFrom(location);
                AddToCache(assembly, assembly.FullName);
            }

            return assembly;
        }

        /// <summary>Looks in the cache, then <see cref="AssemblyPath"/>, then the GAC, then for a compatible version in the GAC.</summary>
        private IAssembly LoadByFullName(string assemblyName)
        {
            if (_loadedAssemblies.TryGetValue(assemblyName, out var assembly))
                return assembly;
            if (TryLoadFromAssemblyPath(assemblyName, out assembly))
                return assembly;
            if (TryLoadFromGac(assemblyName, out assembly))
                return assembly;
            if (TryLoadCompatibleFromGac(assemblyName, out assembly))
                return assembly;
            return null;
        }

        private bool TryLoadFromAssemblyPath(string assemblyName, out IAssembly assembly)
        {
            assembly = null;
            var shortName = assemblyName.Split(',').First();
            var filename = _reflectionApi.GetAssemblyNameInDirectory(AssemblyPath, shortName);
            if (!_reflectionApi.FileExists(filename))
                return false;

            assembly = _reflectionApi.LoadFrom(filename);
            AddToCache(assembly, assemblyName);
            return true;
        }

        private bool TryLoadFromGac(string assemblyName, out IAssembly assembly)
        {
            try
            {
                assembly = _reflectionApi.Load(assemblyName);
                AddToCache(assembly, assemblyName);
                return true;
            }
            catch
            {
                assembly = null;
                return false;
            }
        }

        /// <summary>Loads the version the runtime would bind to, then reflection-only loads that version from the GAC.</summary>
        private bool TryLoadCompatibleFromGac(string assemblyName, out IAssembly assembly)
        {
            try
            {
                var compatible = _reflectionApi.LoadFromAssemblyName(assemblyName);
                if (TryLoadFromGac(compatible.FullName, out assembly))
                    return true;
            }
            catch
            {
                // fall through
            }

            Console.WriteLine("Could not load assembly: " + assemblyName);
            assembly = null;
            return false;
        }

        private void AddToCache(IAssembly assembly, string requestedName)
        {
            AddToCacheUnlessPresent(requestedName, assembly);
            AddToCacheUnlessPresent(assembly.FullName, assembly);
            AddToCacheUnlessPresent(assembly.Location, assembly);
        }

        private void AddToCacheUnlessPresent(string key, IAssembly assembly)
        {
            if (key != null && !_loadedAssemblies.ContainsKey(key))
                _loadedAssemblies.Add(key, assembly);
        }
    }
}
