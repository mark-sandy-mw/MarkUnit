namespace MarkUnit.Assemblies
{
    internal class AssemblySubject : IAssemblySubject
    {
        private readonly IAssemblySource _assemblySource;
        private readonly Quantifier _quantifier;

        internal AssemblySubject(IAssemblySource assemblySource, Quantifier quantifier)
        {
            _assemblySource = assemblySource;
            _quantifier = quantifier;
        }

        public IAssemblyFilter That()
        {
            return ThatOrWhich("that");
        }

        public IAssemblyFilter Which()
        {
            return ThatOrWhich("which");
        }

        private IAssemblyFilter ThatOrWhich(string word)
        {
            PredicateString.Add(word);
            var assemblies = _assemblySource.SolutionAssemblies;
            var assemblyFilter = new ItemSet<IAssemblyInfo>(assemblies);
            var result = new AssemblyFilter(assemblyFilter, _quantifier.NegatesAssertion());
            return _quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
