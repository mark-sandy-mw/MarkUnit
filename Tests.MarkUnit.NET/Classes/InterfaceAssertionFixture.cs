using System;
using MarkUnit;
using MarkUnit.Assemblies;
using MarkUnit.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Tests.MarkUnit.Classes
{
    [TestClass]
    public class InterfaceAssertionFixture
    {
        private Predicate<IClassInfo> _savedPredicate;

        private readonly Mock<IClassInfo> _mockClass1 = new Mock<IClassInfo>();
        private readonly Mock<IClassInfo> _mockClass2 = new Mock<IClassInfo>();

        [TestMethod]
        public void HasNameBasedOnClassName_Should_MatchPatternComputedFromClassType()
        {
            var sut = CreateSystemUnderTest();
            sut.HasNameBasedOnClassName(t => "IInterfaceOfClass1");
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void HasNameBasedOnClassName_Should_MatchRegexReplacementOfClassName()
        {
            // The class mocks are named "A" and "B".
            var sut = CreateSystemUnderTest();
            sut.HasNameBasedOnClassName("^A$", "IInterfaceOfClass1");
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void HasNameBasedOnClassName_Should_ExpectClassNameWithIPrefix_ByDefault()
        {
            _mockClass1.SetupGet(c => c.Name).Returns("InterfaceOfClass1");
            var sut = CreateSystemUnderTest();
            sut.HasNameBasedOnClassName();
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void HasName_Should_RunFilterAgainstAnyImplementedInterface()
        {
            var sut = CreateSystemUnderTest();
            sut.HasName(x => x == nameof(IInterfaceOfClass1));
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void HasNameMatching_Should_MatchStringAgainstAnyImplementedInterface()
        {
            var sut = CreateSystemUnderTest();
            sut.HasNameMatching("*" + nameof(IInterfaceOfClass1).Substring(3));
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void ImplementsInterface_Should_MatchTypeToAnyImplementedInterface()
        {
            var sut = CreateSystemUnderTest();
            sut.ImplementsInterface<IInterfaceOfClass1>();
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
        public void Is_Should_MatchTypeFilterToAnyImplementedInterface()
        {
            var sut = CreateSystemUnderTest();
            sut.Is(t => t == typeof(IInterfaceOfClass1));
            AssertThatSavedPredicateMatchesClass1AndNotClass2();
        }

        [TestMethod]
         public void IsDeclaredInAssembly_Should_MatchAnyInterfaceThatIsDeclaredInAssemblyMatchingFilter()
        {
            // Arrange
            var mockClass1 = new Mock<IClassInfo>();
            var mockClass2 = new Mock<IClassInfo>();
            SetupClass<Class1>(mockClass1, "A", 1);
            SetupClass<MainAssemblySource>(mockClass2, "B", 2);
            var sut = CreateSystemUnderTest(mockClass1.Object, mockClass2.Object);

            // Act
            sut.IsDeclaredInAssembly(a => a == typeof(Class1).Assembly);

            // Assert
            Assert.IsTrue(_savedPredicate(mockClass1.Object));
            Assert.IsFalse(_savedPredicate(mockClass2.Object));
        }

        [TestMethod]
          public void IsDeclaredInAssemblyMatching_Should_MatchAnyInterfaceThatIsDeclaredInAssemblyMatchingGivenPattern()
        {
            // Arrange
            var mockClass1 = new Mock<IClassInfo>();
            var mockClass2 = new Mock<IClassInfo>();
            SetupClass<Class1>(mockClass1, "A", 1);
            SetupClass<MainAssemblySource>(mockClass2, "B", 2);
            var sut = CreateSystemUnderTest(mockClass1.Object, mockClass2.Object);

            // Act
            string thisAssembly = typeof(Class1).Assembly.FullName.Split(',')[0].Substring(3);
            sut.IsDeclaredInAssemblyMatching("*" + thisAssembly);

            // Assert
            Assert.IsTrue(_savedPredicate(mockClass1.Object));
            Assert.IsFalse(_savedPredicate(mockClass2.Object));
        }

        private void SetupClass<T>(Mock<IClassInfo> mock, string name, int index)
        {
            mock.SetupGet(c => c.Name).Returns("A");
            var assemblyMock = new Mock<IAssemblyInfo>();
            assemblyMock.SetupGet(a => a.Name).Returns("Assembly" + index);
            var assembly1 = assemblyMock.Object;
            mock.SetupGet(c => c.Assembly).Returns(assembly1);
            mock.SetupGet(c => c.Name).Returns(name);
            mock.SetupGet(c => c.ClassType).Returns(typeof(T));
        }

        [TestInitialize]
        public void Setup()
        {
            SetupClass<Class1>(_mockClass1, "A", 1);
            SetupClass<Class2>(_mockClass2, "B", 2);
        }

        private void AssertThatSavedPredicateMatchesClass1AndNotClass2()
        {
            Assert.IsTrue(_savedPredicate(_mockClass1.Object));
            Assert.IsFalse(_savedPredicate(_mockClass2.Object));
        }

        private InterfaceAssertion CreateSystemUnderTest()
        {
            return CreateSystemUnderTest(_mockClass1.Object, _mockClass2.Object);
        }
        private InterfaceAssertion CreateSystemUnderTest(IClassInfo class1, IClassInfo class2)
        {
            var verifierMock = new Mock<IAssertionVerifier<IClassInfo>>(MockBehavior.Loose);
            verifierMock.Setup(v => v.AppendCondition(It.IsAny<Predicate<IClassInfo>>())).Callback<Predicate<IClassInfo>>(p => _savedPredicate = p);
            var filter = new ItemSet<IClassInfo>(new[] {class1, class2});
            verifierMock.SetupGet(v => v.Items).Returns(filter);
            var sut = new InterfaceAssertion(verifierMock.Object);
            return sut;
        }
    }
}