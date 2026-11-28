namespace MarkUnit.Classes
{
    internal interface IClassCollectionFactory
    {
        IClassCollection Create(IClassCollector classCollector, Quantifier quantifier);
    }

    internal class ClassCollectionFactory : IClassCollectionFactory
    {
        public IClassCollection Create(IClassCollector classCollector, Quantifier quantifier)
        {
            var classes = classCollector.Get();
            var classFilter = new Filter<IClassInfo>(classes);
            var result = new ClassCondition(classFilter, quantifier.NegatesAssertion());
            return quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
