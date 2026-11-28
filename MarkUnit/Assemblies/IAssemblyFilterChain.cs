namespace MarkUnit.Assemblies
{
    public interface IAssemblyFilterChain : IFilterChain<IAssemblyFilter, IAssemblyAssertion>, IFollowUp<IAssemblyFilter> { }
}
