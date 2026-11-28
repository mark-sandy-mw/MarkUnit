using MarkUnit.Assemblies;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit.Assemblies
{
    [TestClass]
    public class AssemblyAssertionChainFixture
    {
        [TestMethod]
        public void Check_Should_InvokeCheckCallback()
        {
            var checkCount = 0;
            var sut = new AssemblyAssertionChain(new Mock<IAssemblyAssertion>().Object, () => checkCount++);
            sut.Check();
            Assert.AreEqual(1, checkCount);
        }

        [TestMethod]
        public void And_Should_ReturnAssertion()
        {
            var assertion = new Mock<IAssemblyAssertion>().Object;
            var sut = new AssemblyAssertionChain(assertion, () => { });
            Assert.AreSame(assertion, sut.And());
        }
    }
}
