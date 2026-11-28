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
            return WhichOrThat("that");
        }

        private IInterfaceAssertion WhichOrThat(string word)
        {
            PredicateString.Add(word);
            return _interfaceAssertion;
        }

        public IInterfaceAssertion Which()
        {
            return WhichOrThat("which");
        }
    }
}