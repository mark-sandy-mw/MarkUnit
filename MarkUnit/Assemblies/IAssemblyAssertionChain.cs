namespace MarkUnit.Assemblies
{
    public interface IAssemblyAssertionChain
        : IAndChainable<IAssemblyAssertion>,
          ICheckable { }
}
