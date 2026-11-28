namespace MarkUnit.Classes
{
    internal class ClassPredicate : IClassPredicate
    {
        private readonly IClassCollectionFactory _classCollectionFactory;
        private readonly IClassCollector _classCollector;
        private readonly Quantifier _quantifier;

        public ClassPredicate(IClassCollector classCollector, Quantifier quantifier)
            : this(classCollector, quantifier, new ClassCollectionFactory())
        {
        }

        public ClassPredicate(IClassCollector classCollector, Quantifier quantifier, IClassCollectionFactory classCollectionFactory)
        {
            _classCollector = classCollector;
            _quantifier = quantifier;
            _classCollectionFactory = classCollectionFactory;
        }

        public IClassCollection That()
        {
            return ThatOrWhich("that");
        }

        private IClassCollection ThatOrWhich(string word)
        {
            PredicateString.Add(word);
            return _classCollectionFactory.Create(_classCollector, _quantifier);
        }

        public IClassCollection Which()
        {
            return ThatOrWhich("which");
        }
    }
}
