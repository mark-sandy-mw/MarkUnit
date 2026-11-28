namespace MarkUnit.Classes
{
    public interface IClassAssertionChain
        : IAndChainable<IClassAssertion>,
          ICheckable { }
}
