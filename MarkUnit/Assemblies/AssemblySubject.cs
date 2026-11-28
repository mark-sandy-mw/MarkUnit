namespace MarkUnit.Assemblies
{
    public class AssemblySubject : IAssemblySubject
    {
        private readonly IAssemblyCollector _assemblyCollector;
        private readonly Quantifier _quantifier;

        internal AssemblySubject(IAssemblyCollector assemblyCollector, Quantifier quantifier)
        {
            _assemblyCollector = assemblyCollector;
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
            var assemblies = _assemblyCollector.Get();
            var assemblyFilter = new ItemSet<IAssemblyInfo>(assemblies);
            var result = new AssemblyFilter(assemblyFilter, _quantifier.NegatesAssertion());
            return _quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
