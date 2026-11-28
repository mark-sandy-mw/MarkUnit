using MarkUnit.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass]
    public class ClassAssertionChainFixture
    {
        [TestMethod]
        public void Check_Should_InvokeCheckCallback()
        {
            var checkCount = 0;
            var sut = new ClassAssertionChain(new Mock<IClassAssertion>().Object, () => checkCount++);
            sut.Check();
            Assert.AreEqual(1, checkCount);
        }

        [TestMethod]
        public void And_Should_ReturnAssertion()
        {
            var assertion = new Mock<IClassAssertion>().Object;
            var sut = new ClassAssertionChain(assertion, () => { });
            Assert.AreSame(assertion, sut.And());
        }
    }
}
