namespace MarkUnit.Assemblies
{
    internal class AssemblyFilterChain
        : FilterChainBase<IAssemblyFilter, IAssemblyAssertion, IAssemblyInfo>,
          IAssemblyFilterChain
    {
        public AssemblyFilterChain(IAssemblyFilter filter, IItemSet<IAssemblyInfo> items, bool negateAssertion)
            : base(filter, items, negateAssertion, (filtered, negate) => new AssemblyAssertion(filtered, negate)) { }
    }
}
