namespace MarkUnit.Classes
{
    internal interface IClassFilterFactory
    {
        IClassFilter Create(IClassCollector classCollector, Quantifier quantifier);
    }

    internal class ClassFilterFactory : IClassFilterFactory
    {
        public IClassFilter Create(IClassCollector classCollector, Quantifier quantifier)
        {
            var classes = classCollector.Get();
            var classFilter = new ItemSet<IClassInfo>(classes);
            var result = new ClassFilter(classFilter, quantifier.NegatesAssertion());
            return quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
