namespace MarkUnit.Assemblies
{
    public class AssemblyPredicate : IAssemblyPredicate
    {
        private readonly IAssemblyCollector _assemblyCollector;
        private readonly Quantifier _quantifier;

        internal AssemblyPredicate(IAssemblyCollector assemblyCollector, Quantifier quantifier)
        {
            _assemblyCollector = assemblyCollector;
            _quantifier = quantifier;
        }

        public IAssemblyCollection That()
        {
            return ThatOrWhich("that");
        }

        public IAssemblyCollection Which()
        {
            return ThatOrWhich("which");
        }

        private IAssemblyCollection ThatOrWhich(string word)
        {
            PredicateString.Add(word);
            var assemblies = _assemblyCollector.Get();
            var assemblyFilter = new Filter<IAssemblyInfo>(assemblies);
            var result = new AssemblyCollection(assemblyFilter, _quantifier.NegatesAssertion());
            return _quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
