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
            Instances.ImmediateCheck = false;
        }

        [TestMethod()]
        public void WithImmediateCheck_Should_Set_Static_ImmediateCheckField_To_True()
        {
            new Solution(new Mock<IAssemblyCollector>().Object).WithImmediateCheck();
            Assert.IsTrue(Instances.ImmediateCheck);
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

        private static Solution CreateSolutionOfThisTestAssembly()
        {
            return Solution.Create().FromMainAssembly(typeof(SolutionFixture).Assembly).Matching("Tests.MarkUnit");
        }
    }
}