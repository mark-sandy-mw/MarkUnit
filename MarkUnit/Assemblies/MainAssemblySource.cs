using System.Collections.Generic;
using System.Linq;

namespace MarkUnit.Assemblies
{
    /// <summary>Loads a main assembly and, recursively, everything it references (<c>Solution.FromMainAssembly</c>).</summary>
    internal class MainAssemblySource : IAssemblySource
    {
        private readonly IAssemblyLoader _assemblyLoader;
        private IAssembly _mainAssembly;
        private bool _loaded;

        public MainAssemblySource(IAssemblyLoader assemblyLoader)
        {
            _assemblyLoader = assemblyLoader;
        }

        public IAssembly MainAssembly
        {
            get => _mainAssembly;
            set
            {
                _mainAssembly = value;
                _loaded = false;
                _assemblyLoader.AssemblyPath = System.IO.Path.GetDirectoryName(value?.Location);
            }
        }

        public string Pattern { get; set; }

        public IEnumerable<IAssemblyInfo> SolutionAssemblies
        {
            get
            {
                if (!_loaded)
                {
                    _assemblyLoader.LoadWithReferences(MainAssembly);
                    _loaded = true;
                }

                return _assemblyLoader.AllAssemblies.Where(a => a.Name.Matches(Pattern)).ToArray();
            }
        }
    }
}
