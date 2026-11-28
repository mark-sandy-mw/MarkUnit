namespace MarkUnit.Classes
{
    internal class ClassFilterChain
        : FilterChainBase<IClassFilter, IClassAssertion, IClassInfo>,
          IClassFilterChain
    {
        public ClassFilterChain(IClassFilter filter, IItemSet<IClassInfo> items, bool negateAssertion)
            : base(filter, items, negateAssertion, (filtered, negate) => new ClassAssertion(filtered, negate)) { }
    }
}
