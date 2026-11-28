namespace MarkUnit.Classes
{
    internal class ClassSubject : IClassSubject
    {
        private readonly IClassFilterFactory _classCollectionFactory;
        private readonly IClassCollector _classCollector;
        private readonly Quantifier _quantifier;

        public ClassSubject(IClassCollector classCollector, Quantifier quantifier)
            : this(classCollector, quantifier, new ClassFilterFactory())
        {
        }

        public ClassSubject(IClassCollector classCollector, Quantifier quantifier, IClassFilterFactory classCollectionFactory)
        {
            _classCollector = classCollector;
            _quantifier = quantifier;
            _classCollectionFactory = classCollectionFactory;
        }

        public IClassFilter That()
        {
            return ThatOrWhich("that");
        }

        private IClassFilter ThatOrWhich(string word)
        {
            PredicateString.Add(word);
            return _classCollectionFactory.Create(_classCollector, _quantifier);
        }

        public IClassFilter Which()
        {
            return ThatOrWhich("which");
        }
    }
}
