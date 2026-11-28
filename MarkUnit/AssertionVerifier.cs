using System;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// Compares the items selected by the filters with the items that also satisfy the assertions.
    /// Normally every selected item must satisfy the assertions; with <c>negateAssertion</c>
    /// (<c>NoClass()</c>, <c>OnlyAClass()</c>, ...) none may.
    /// </summary>
    internal class AssertionVerifier<T> : IAssertionVerifier<T> where T : INamedComponent
    {
        private readonly IItemSet<T> _assertions;
        private readonly bool _negateAssertion;
        private readonly ITestResultLogger _testResultLogger;

        public AssertionVerifier(IItemSet<T> items, IItemSet<T> assertions, bool negateAssertion, ITestResultLogger testResultLogger)
        {
            Items = items;
            _assertions = assertions;
            _negateAssertion = negateAssertion;
            _testResultLogger = testResultLogger;
        }

        public IItemSet<T> Items { get; }

        private bool TestsPassed()
        {
            return _negateAssertion
                ? !_assertions.FilteredItems.Any()
                : _assertions.FilteredItems.Count() == Items.FilteredItems.Count();
        }

        void IAssertionVerifier<T>.Verify()
        {
            _assertions.Materialize();
            if (TestsPassed())
            {
                _testResultLogger.LogTestsPassed();
            }
            else
            {
                var failedItems = _negateAssertion ? _assertions.FilteredItems : Items.FilteredItems.Except(_assertions.FilteredItems);
                _testResultLogger.LogTestsFailed(failedItems.Cast<INamedComponent>());
            }
        }

        public void Negate()
        {
            _assertions.Negate();
        }

        public void AppendCondition(Predicate<T> func)
        {
            _assertions.AppendCondition(func);
        }
    }
}
