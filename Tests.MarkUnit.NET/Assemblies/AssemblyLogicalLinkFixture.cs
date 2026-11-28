using MarkUnit.Assemblies;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit.Assemblies
{
    [TestClass]
    public class AssemblyLogicalLinkFixture
    {
        [TestMethod]
        public void Check_Should_InvokeCheckCallback()
        {
            var checkCount = 0;
            var sut = new AssemblyLogicalLink(new Mock<IAssemblyTestCondition>().Object, () => checkCount++);
            sut.Check();
            Assert.AreEqual(1, checkCount);
        }

        [TestMethod]
        public void And_Should_ReturnAssertion()
        {
            var assertion = new Mock<IAssemblyTestCondition>().Object;
            var sut = new AssemblyLogicalLink(assertion, () => { });
            Assert.AreSame(assertion, sut.And());
        }
    }
}
