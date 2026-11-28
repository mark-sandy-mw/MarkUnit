using System.Collections.Generic;
using System.Linq;
using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    internal class ClassSource : IClassSource
    {
        private readonly IClassLoader _classLoader;
        private readonly IClassDependencyAnalyzer _dependencyAnalyzer;

        public ClassSource(IClassLoader classLoader, IClassDependencyAnalyzer dependencyAnalyzer)
        {
            _classLoader = classLoader;
            _dependencyAnalyzer = dependencyAnalyzer;
        }

        public IItemSet<IAssemblyInfo> Assemblies { get; set; }

        public IEnumerable<IClassInfo> GetClasses()
        {
            return _classLoader.LoadFromAssemblies(Assemblies).Select(Analyze);
        }

        private IClassInfo Analyze(IClassInfo classInfo)
        {
            _dependencyAnalyzer.Analyze(classInfo);
            return classInfo;
        }
    }
}
