using MarkUnit.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass]
    public class ClassLogicalLinkFixture
    {
        [TestMethod]
        public void Check_Should_InvokeCheckCallback()
        {
            var checkCount = 0;
            var sut = new ClassLogicalLink(new Mock<IClassTestCondition>().Object, () => checkCount++);
            sut.Check();
            Assert.AreEqual(1, checkCount);
        }

        [TestMethod]
        public void And_Should_ReturnAssertion()
        {
            var assertion = new Mock<IClassTestCondition>().Object;
            var sut = new ClassLogicalLink(assertion, () => { });
            Assert.AreSame(assertion, sut.And());
        }
    }
}
