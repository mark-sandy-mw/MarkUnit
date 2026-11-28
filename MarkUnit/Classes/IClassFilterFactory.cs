namespace MarkUnit.Classes
{
    internal interface IClassFilterFactory
    {
        IClassFilter Create(IClassSource classSource, Quantifier quantifier);
    }

    internal class ClassFilterFactory : IClassFilterFactory
    {
        public IClassFilter Create(IClassSource classSource, Quantifier quantifier)
        {
            var classes = classSource.GetClasses();
            var classFilter = new ItemSet<IClassInfo>(classes);
            var result = new ClassFilter(classFilter, quantifier.NegatesAssertion());
            return quantifier.InvertsFilter() ? result.Not() : result;
        }
    }
}
