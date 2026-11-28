using System;
using System.IO;
using MarkUnit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit
{
    [TestClass]
    public class TestResultLoggerFixture
    {
        private TextWriter _originalOut;
        private StringWriter _output;

        [TestInitialize]
        public void RedirectConsole()
        {
            _originalOut = Console.Out;
            _output = new StringWriter();
            Console.SetOut(_output);
            PredicateString.Start("Each class that has name matching 'X' should");
        }

        [TestCleanup]
        public void RestoreConsole()
        {
            Console.SetOut(_originalOut);
        }

        [TestMethod]
        public void LogTestsFailed_Should_ThrowWithPredicateAndFailingComponents()
        {
            var component = new Mock<INamedComponent>();
            component.SetupGet(c => c.Name).Returns("FailingClass");

            var exception = Assert.ThrowsException<TestNotPassedException>(
                () => new TestResultLogger().LogTestsFailed(new[] { component.Object }));

            StringAssert.Contains(exception.Message, "Each class that has name matching 'X' should");
            StringAssert.Contains(exception.Message, "FailingClass");
        }

        [TestMethod]
        public void LogTestsPassed_Should_WritePredicate_ByDefault()
        {
            new TestResultLogger().LogTestsPassed();
            StringAssert.Contains(_output.ToString(), "Passed: Each class");
        }

        [TestMethod]
        public void LogTestsPassed_Should_WriteNothing_WhenReportPassedIsFalse()
        {
            new TestResultLogger(reportPassed: false).LogTestsPassed();
            Assert.AreEqual(string.Empty, _output.ToString());
        }
    }
}
