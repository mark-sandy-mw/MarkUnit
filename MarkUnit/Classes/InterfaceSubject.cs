namespace MarkUnit.Classes
{
    internal class InterfaceSubject : IInterfaceSubject
    {
        private readonly InterfaceAssertion _interfaceAssertion;

        public InterfaceSubject(IAssertionVerifier<IClassInfo> verifier)
        {
            _interfaceAssertion = new InterfaceAssertion(new ClassToInterfaceItemSet(verifier.Items), false);
        }

        public IInterfaceAssertion That()
        {
            return ThatOrWhich("that");
        }

        public IInterfaceAssertion Which()
        {
            return ThatOrWhich("which");
        }

        private IInterfaceAssertion ThatOrWhich(string word)
        {
            PredicateString.Add(word);
            return _interfaceAssertion;
        }
    }
}