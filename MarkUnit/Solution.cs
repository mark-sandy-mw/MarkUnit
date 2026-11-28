using System.Reflection;
using MarkUnit.Assemblies;
using MarkUnit.Classes;

namespace MarkUnit
{
    /// <summary>
    /// Entry point: <c>Solution.Create().FromPath(..)</c> or <c>.FromMainAssembly(..)</c>, optionally
    /// <c>.Matching("XY.*")</c>, then start rules with <c>EachClass()</c>, <c>NoAssembly()</c>, ...
    /// </summary>
    public class Solution
    {
        private IAssemblySource _assemblySource;

        internal Solution(IAssemblySource assemblySource)
        {
            _assemblySource = assemblySource;
        }

        public static Solution Create()
        {
            return new Solution(null);
        }

        /// <summary>Uses the given assembly and everything it references (recursively).</summary>
        public Solution FromMainAssembly(Assembly mainAssembly)
        {
            var assemblySource = Services.CreateMainAssemblySource();
            assemblySource.MainAssembly = new AssemblyWrapper(mainAssembly);
            _assemblySource = assemblySource;
            return this;
        }

        /// <summary>Uses the .dll and .exe files in <paramref name="path"/>.</summary>
        public Solution FromPath(string path)
        {
            var assemblySource = Services.CreateDirectoryAssemblySource();
            assemblySource.Path = path;
            _assemblySource = assemblySource;
            return this;
        }

        /// <summary>Restricts the solution to assemblies whose name matches the wildcard <paramref name="pattern"/>, e.g. <c>"XY.*"</c>.</summary>
        public Solution Matching(string pattern)
        {
            _assemblySource.Pattern = pattern;
            return this;
        }

        public Solution WithImmediateCheck()
        {
            Services.ImmediateCheck = true;
            return this;
        }

        public IAssemblySubject EachAssembly()
        {
            PredicateString.Start("Each assembly");
            return CreateAssemblySubject(Quantifier.Each);
        }

        public IAssemblySubject NoAssembly()
        {
            PredicateString.Start("No assembly");
            return CreateAssemblySubject(Quantifier.No);
        }

        public IAssemblySubject OnlyAnAssembly()
        {
            PredicateString.Start("Only an assembly");
            return CreateAssemblySubject(Quantifier.Only);
        }

        public IClassSubject EachClass()
        {
            PredicateString.Start("Each class");
            return CreateClassSubject(Quantifier.Each);
        }

        public IClassSubject NoClass()
        {
            PredicateString.Start("No class");
            return CreateClassSubject(Quantifier.No);
        }

        public IClassSubject OnlyAClass()
        {
            PredicateString.Start("Only a class");
            return CreateClassSubject(Quantifier.Only);
        }

        private IAssemblySubject CreateAssemblySubject(Quantifier quantifier)
        {
            return new AssemblySubject(_assemblySource, quantifier);
        }

        private IClassSubject CreateClassSubject(Quantifier quantifier)
        {
            var classSource = Services.CreateClassSource();
            classSource.Assemblies = new ItemSet<IAssemblyInfo>(_assemblySource.SolutionAssemblies);
            return new ClassSubject(classSource, quantifier);
        }
    }
}
