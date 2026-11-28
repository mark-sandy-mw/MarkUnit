namespace MarkUnit.Classes
{
    internal class ClassFilterCondition
        : FilterConditionBase<IClassCollection, IClassTestCondition, IClassInfo>,
          IReducedClassCollection
    {
        public ClassFilterCondition(IClassCollection condition, IFilter<IClassInfo> filter, bool negateAssertion)
            : base(condition, filter, negateAssertion, (items, negate) => new ClassRule(items, negate)) { }
    }
}
