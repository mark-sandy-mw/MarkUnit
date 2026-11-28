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
            var classSource = new Mock<IClassSource>().Object;
            var classFilterFactoryMock = new Mock<IClassFilterFactory>();
            var sut = new ClassSubject(classSource, Quantifier.Only, classFilterFactoryMock.Object);
            sut.That();
            classFilterFactoryMock.Verify(x => x.Create(classSource, Quantifier.Only), Times.Once);
        }

        [TestMethod]
        public void Which_Should_CreateClassFilterFromFactory()
        {
            var classSource = new Mock<IClassSource>().Object;
            var classFilterFactoryMock = new Mock<IClassFilterFactory>();
            var sut = new ClassSubject(classSource, Quantifier.Only, classFilterFactoryMock.Object);
            sut.Which();
            classFilterFactoryMock.Verify(x => x.Create(classSource, Quantifier.Only), Times.Once);
        }
    }
}
