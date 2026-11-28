using System.Reflection;
using MarkUnit.Assemblies;
using MarkUnit.Classes;

namespace MarkUnit
{
    public class Solution
    {
        static Solution()
        {
        }

        public static Solution Create()
        {
            return new Solution(null);
        }

        public Solution FromMainAssembly(Assembly mainAssembly)
        {
            var assemblyCollector = Instances.AssemblyCollector;
            assemblyCollector.MainAssembly = new AssemblyWrapper(mainAssembly);
            _assemblyCollector = assemblyCollector;
            return this;
        }

        public Solution FromPath(string path)
        {
            var directoryAssemblyCollector = Instances.DirectoryAssemblyCollector;
            directoryAssemblyCollector.Path = path;
            _assemblyCollector = directoryAssemblyCollector;
            return this;
        }

        public Solution Matching(string pattern)
        {
            _assemblyCollector.Pattern = pattern;
            return this;
        }

        public Solution WithImmediateCheck()
        {
            Instances.ImmediateCheck = true;
            return this;
        }
        public static Solution Create(string path, string pattern=null)
        {
            var assemblyCollector = Instances.DirectoryAssemblyCollector;
            assemblyCollector.Path = path;
            assemblyCollector.Pattern = pattern;
            return new Solution(assemblyCollector);
        }

        private   IAssemblyCollector _assemblyCollector;

        public Solution(IAssemblyCollector assemblyCollector)
        {
            _assemblyCollector = assemblyCollector;
        
        }

        private IAssemblySubject CreateAssembly(Quantifier quantifier)
        {
            return new AssemblySubject(_assemblyCollector, quantifier);
        }

        public IAssemblySubject NoAssembly()
        {
            PredicateString.Start("No assembly");
            return CreateAssembly(Quantifier.No);
        }

        public IAssemblySubject EachAssembly()
        {
            PredicateString.Start("Each assembly");
            return CreateAssembly(Quantifier.Each);
        }

        private IClassSubject CreateClass(Quantifier quantifier)
        {
            var classCollector = Instances.ClassCollector;
            classCollector.Assemblies=new ItemSet<IAssemblyInfo>(_assemblyCollector.SolutionAssemblies);
            return new ClassSubject(classCollector, quantifier);
        }

        public IClassSubject OnlyAClass()
        {
            PredicateString.Start("Only a class");
            return CreateClass(Quantifier.Only);
        }

        public IAssemblySubject OnlyAnAssembly()
        {
            PredicateString.Start("Only an assembly");
            return CreateAssembly(Quantifier.Only);
        }

        public IClassSubject EachClass()
        {
            PredicateString.Start("Each class");
            return CreateClass(Quantifier.Each);
        }

        public IClassSubject NoClass()
        {
            PredicateString.Start("No class");
            return CreateClass(Quantifier.No);
        }
    }
}