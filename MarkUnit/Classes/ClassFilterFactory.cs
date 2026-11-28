namespace MarkUnit.Classes
{
    internal class ClassFilterFactory : IClassFilterFactory
    {
        public IClassFilter Create(IClassSource classSource, Quantifier quantifier)
        {
            var classes = new ItemSet<IClassInfo>(classSource.GetClasses());
            var result = new ClassFilter(classes, quantifier.NegatesAssertion());
            return quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
