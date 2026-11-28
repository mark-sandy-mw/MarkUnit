namespace MarkUnit.Assemblies
{
    internal class AssemblyFilterCondition
        : FilterConditionBase<IAssemblyCollection, IAssemblyTestCondition, IAssemblyInfo>,
          IReducedAssemblyCollection
    {
        public AssemblyFilterCondition(IAssemblyCollection condition, IFilter<IAssemblyInfo> filter, bool negateAssertion)
            : base(condition, filter, negateAssertion, (items, negate) => new AssemblyRule(items, negate)) { }
    }
}
