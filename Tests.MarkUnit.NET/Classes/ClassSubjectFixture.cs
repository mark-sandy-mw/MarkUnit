using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkUnit;
using MarkUnit.Classes;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass()]
    public class ClassSubjectFixture
    {
        [TestMethod]
        public void That_Should_CreateClassFilterFromFactory()
        {
            var classCollector = new Mock<IClassCollector>().Object;
            var classFilterFactoryMock = new Mock<IClassFilterFactory>();
            var sut = new ClassSubject(classCollector, Quantifier.Only, classFilterFactoryMock.Object);
            sut.That();
            classFilterFactoryMock.Verify(x => x.Create(classCollector, Quantifier.Only), Times.Once);
        }

        [TestMethod]
        public void Which_Should_CreateClassFilterFromFactory()
        {
            var classCollector = new Mock<IClassCollector>().Object;
            var classFilterFactoryMock = new Mock<IClassFilterFactory>();
            var sut = new ClassSubject(classCollector, Quantifier.Only, classFilterFactoryMock.Object);
            sut.Which();
            classFilterFactoryMock.Verify(x => x.Create(classCollector, Quantifier.Only), Times.Once);
        }
    }
}
