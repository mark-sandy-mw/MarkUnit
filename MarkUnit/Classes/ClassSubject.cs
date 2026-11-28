namespace MarkUnit.Classes
{
    internal class ClassSubject : IClassSubject
    {
        private readonly IClassFilterFactory _classCollectionFactory;
        private readonly IClassSource _classSource;
        private readonly Quantifier _quantifier;

        public ClassSubject(IClassSource classSource, Quantifier quantifier)
            : this(classSource, quantifier, new ClassFilterFactory())
        {
        }

        public ClassSubject(IClassSource classSource, Quantifier quantifier, IClassFilterFactory classCollectionFactory)
        {
            _classSource = classSource;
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
            return _classCollectionFactory.Create(_classSource, _quantifier);
        }

        public IClassFilter Which()
        {
            return ThatOrWhich("which");
        }
    }
}
