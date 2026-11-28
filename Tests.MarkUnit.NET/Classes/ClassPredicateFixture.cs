using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkUnit;
using MarkUnit.Classes;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass()]
    public class ClassPredicateFixture
    {
        [TestMethod]
        public void That_Should_CreateClassCollectionFromFactory()
        {
            var classCollector = new Mock<IClassCollector>().Object;
            var classCollectionFactoryMock = new Mock<IClassCollectionFactory>();
            var sut = new ClassPredicate(classCollector, Quantifier.Only, classCollectionFactoryMock.Object);
            sut.That();
            classCollectionFactoryMock.Verify(x => x.Create(classCollector, Quantifier.Only), Times.Once);
        }

        [TestMethod]
        public void Which_Should_CreateClassCollectionFromFactory()
        {
            var classCollector = new Mock<IClassCollector>().Object;
            var classCollectionFactoryMock = new Mock<IClassCollectionFactory>();
            var sut = new ClassPredicate(classCollector, Quantifier.Only, classCollectionFactoryMock.Object);
            sut.Which();
            classCollectionFactoryMock.Verify(x => x.Create(classCollector, Quantifier.Only), Times.Once);
        }
    }
}
