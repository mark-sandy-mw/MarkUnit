namespace MarkUnit.Classes
{
    public interface IInterfaceAssertionChain
        : IAndChainable<IInterfaceAssertion>,
          ICheckable { }
}
