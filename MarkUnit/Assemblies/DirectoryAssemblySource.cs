using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarkUnit.Assemblies
{
    /// <summary>Loads the .dll/.exe files of a directory whose assembly name matches the pattern (<c>Solution.FromPath</c>).</summary>
    internal class DirectoryAssemblySource : IAssemblySource
    {
        private readonly List<IAssemblyInfo> _assembliesInDirectory = new List<IAssemblyInfo>();
        private readonly IAssemblyLoader _assemblyLoader;
        private string _path;
        private bool _loaded;

        public DirectoryAssemblySource(IAssemblyLoader assemblyLoader)
        {
            _assemblyLoader = assemblyLoader;
        }

        public string Path
        {
            get => _path;
            set
            {
                _path = value;
                _loaded = false;
                _assemblyLoader.AssemblyPath = value;
            }
        }

        public string Pattern { get; set; }

        public IEnumerable<IAssemblyInfo> SolutionAssemblies
        {
            get
            {
                if (!_loaded)
                {
                    LoadAssembliesInDirectory();
                    _loaded = true;
                }

                return _assembliesInDirectory;
            }
        }

        private bool IsSolutionAssemblyFile(string file)
        {
            var extension = System.IO.Path.GetExtension(file);
            var isAssemblyFile = string.Equals(extension, ".dll", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(extension, ".exe", StringComparison.OrdinalIgnoreCase);
            return isAssemblyFile && System.IO.Path.GetFileNameWithoutExtension(file).Matches(Pattern);
        }

        private void LoadAssembliesInDirectory()
        {
            _assembliesInDirectory.Clear();
            Console.Write("read assemblies: ");
            foreach (var file in Directory.EnumerateFiles(Path).Where(IsSolutionAssemblyFile))
            {
                Console.Write(".");
                var assembly = _assemblyLoader.LoadAssembly(file);
                if (assembly != null)
                    _assembliesInDirectory.Add(assembly);
                else
                    Console.WriteLine("Could not load assembly: " + file);
            }

            Console.WriteLine();
        }
    }
}
