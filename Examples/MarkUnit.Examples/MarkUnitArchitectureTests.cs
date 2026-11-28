using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MarkUnit.Examples
{
    /// <summary>
    /// MarkUnit checking its own architecture: the conventions described in the repository's CLAUDE.md
    /// and README, written down as rules so that they can't erode.
    /// </summary>
    [TestClass]
    public class MarkUnitArchitectureTests
    {
        private static readonly Solution MarkUnitLibrary = Solution.Create()
            .FromMainAssembly(typeof(Solution).Assembly)
            .Matching("MarkUnit");

        [TestMethod]
        public void StageClasses_Should_ImplementTheInterfaceNamedAfterThem()
        {
            // ClassFilter : IClassFilter, AssemblyAssertionChain : IAssemblyAssertionChain, ...
            MarkUnitLibrary.EachClass()
                .That().HasName(n => n.EndsWith("Subject") || n.EndsWith("Filter") || n.EndsWith("FilterChain")
                                     || n.EndsWith("Assertion") || n.EndsWith("AssertionChain"))
                .And().Is(t => !t.IsAbstract)
                .Should().ImplementInterface().That().HasNameBasedOnClassName()
                .Check();
        }

        [TestMethod]
        public void OnlyTheEntryPointAndTheException_Should_BePublicClasses()
        {
            // Everything else is an implementation detail behind the public interfaces.
            MarkUnitLibrary.OnlyAClass()
                .That().HasName(n => n == "Solution" || n == "TestNotPassedException")
                .Should().Be(t => t.IsPublic)
                .Check();
        }

        [TestMethod]
        public void TheLibrary_Should_NotDependOnATestFrameworkOrAContainer()
        {
            MarkUnitLibrary.EachAssembly().That().HasNameMatching("MarkUnit")
                .Should().Not().ReferenceAssembliesMatching("Microsoft.VisualStudio.*")
                .And().Not().ReferenceAssemblyNamed("Ninject")
                .Check();
        }
    }
}
