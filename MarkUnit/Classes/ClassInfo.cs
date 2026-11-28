using System;
using System.Collections.Generic;
using System.Linq;
using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    internal class ClassInfo : IClassInfo
    {
        private readonly HashSet<IClassInfo> _referencedClasses = new HashSet<IClassInfo>();

        public ClassInfo(IAssemblyInfo assembly, Type type)
        {
            ClassType = type;
            Assembly = assembly;
        }

        public string Name => ClassType.Name;

        public Type ClassType { get; }

        public IAssemblyInfo Assembly { get; }

        public string Namespace => ClassType.Namespace;

        public IEnumerable<IClassInfo> ReferencedClasses => _referencedClasses;

        public IEnumerable<string> ReferencedNamespaces => _referencedClasses.Select(c => c.Namespace).Distinct();

        public void AddReferencedClass(IClassInfo referencedClass)
        {
            _referencedClasses.Add(referencedClass);
        }
    }
}
