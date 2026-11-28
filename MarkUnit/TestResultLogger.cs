using System;
using System.Collections.Generic;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// Writes the result of a rule to the console and throws <see cref="TestNotPassedException"/>
    /// when the rule fails, so that the hosting unit test fails too.
    /// </summary>
    internal class TestResultLogger : ITestResultLogger
    {
        private readonly bool _reportPassed;

        /// <param name="reportPassed">false suppresses the output for passing rules (see <c>Solution.WithImmediateCheck()</c>).</param>
        public TestResultLogger(bool reportPassed = true)
        {
            _reportPassed = reportPassed;
        }

        public void LogTestsPassed()
        {
            if (_reportPassed)
                Console.WriteLine("Passed: " + PredicateString.Text);
        }

        public void LogTestsFailed(IEnumerable<INamedComponent> errorItems)
        {
            var message = "Failed: " + PredicateString.Text + Environment.NewLine
                          + "The following components fail the architectual predicate:" + Environment.NewLine
                          + string.Join(", ", errorItems.Select(e => e.Name));
            Console.WriteLine(message);
            Console.WriteLine();
            throw new TestNotPassedException(message);
        }
    }
}
