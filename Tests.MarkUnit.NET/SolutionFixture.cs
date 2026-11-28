using Microsoft.VisualStudio.TestTools.UnitTesting;
using MarkUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MarkUnit.Assemblies;
using Moq;

namespace Tests.MarkUnit
{
    [TestClass()]
    public class SolutionFixture
    {
        [TestCleanup]
        public void ResetImmediateCheck()
        {
            Services.ImmediateCheck = false;
        }

        [TestMethod()]
        public void WithImmediateCheck_Should_Set_Static_ImmediateCheckField_To_True()
        {
            new Solution(new Mock<IAssemblySource>().Object).WithImmediateCheck();
            Assert.IsTrue(Services.ImmediateCheck);
        }

        [TestMethod]
        public void Check_Should_Pass_WhenRuleHolds()
        {
            CreateSolutionOfThisTestAssembly()
                .EachClass().That().HasNameMatching(nameof(SolutionFixture))
                .Should().BeDeclaredInNamespaceMatching("Tests.MarkUnit")
                .Check();
        }

        [TestMethod]
        public void Check_Should_ThrowTestNotPassedException_WhenRuleIsViolated()
        {
            var rule = CreateSolutionOfThisTestAssembly()
                .EachClass().That().HasNameMatching(nameof(SolutionFixture))
                .Should().HaveNameMatching("SomethingElse");

            var exception = Assert.ThrowsException<TestNotPassedException>(() => rule.Check());
            StringAssert.Contains(exception.Message, nameof(SolutionFixture));
        }

        [TestMethod]
        public void AssemblyRules_Should_OnlyCheckSolutionAssemblies_NotReferencedFrameworkAssemblies()
        {
            // The test assembly references mscorlib, System, MarkUnit, Moq, ...; only "Tests.MarkUnit" matches the pattern.
            CreateSolutionOfThisTestAssembly()
                .NoAssembly().That().HasNameMatching("*")
                .Should().HaveName(n => n.StartsWith("System") || n == "mscorlib")
                .Check();
        }

        [TestMethod]
        public void FromPath_Should_MatchPatternAgainstAssemblyName()
        {
            var directory = System.IO.Path.GetDirectoryName(typeof(SolutionFixture).Assembly.Location);
            var rule = Solution.Create().FromPath(directory).Matching("Tests.MarkUnit")
                .EachAssembly().That().HasNameMatching("Tests.MarkUnit")
                .Should().ReferenceAssemblyNamed("SomethingElse");

            // Throws only if the assembly was found: the pattern has no ".dll" and still selects Tests.MarkUnit.dll.
            var exception = Assert.ThrowsException<TestNotPassedException>(() => rule.Check());
            StringAssert.Contains(exception.Message, "Tests.MarkUnit");
        }

        [TestMethod]
        public void FilterNot_Should_NegateTheNextFilterCondition()
        {
            // Every class except SolutionFixture is not named SolutionFixture.
            CreateSolutionOfThisTestAssembly()
                .EachClass().That().Not().HasNameMatching(nameof(SolutionFixture))
                .Should().Not().HaveNameMatching(nameof(SolutionFixture))
                .Check();
        }

        [TestMethod]
        public void OnlyAClass_Should_Fail_WhenAClassOutsideTheFilterSatisfiesTheAssertion()
        {
            // "Only a class named SolutionFixture should be declared in Tests.MarkUnit" is false:
            // the other fixtures are declared there too.
            var rule = CreateSolutionOfThisTestAssembly()
                .OnlyAClass().That().HasNameMatching(nameof(SolutionFixture))
                .Should().BeDeclaredInNamespaceMatching("Tests.MarkUnit*");

            var exception = Assert.ThrowsException<TestNotPassedException>(() => rule.Check());
            StringAssert.Contains(exception.Message, nameof(TestResultLoggerFixture));
        }

        private static Solution CreateSolutionOfThisTestAssembly()
        {
            return Solution.Create().FromMainAssembly(typeof(SolutionFixture).Assembly).Matching("Tests.MarkUnit");
        }
    }
}