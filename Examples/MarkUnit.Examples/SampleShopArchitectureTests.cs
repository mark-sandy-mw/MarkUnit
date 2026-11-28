using MarkUnit.Examples.SampleShop.Data;
using MarkUnit.Examples.SampleShop.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MarkUnit.Examples
{
    /// <summary>
    /// Architecture rules for the small layered application in the <c>SampleShop</c> folder:
    /// <c>Web</c> → <c>Services</c> → <c>Domain</c> ← <c>Data</c>.
    /// Each test shows one kind of rule; they all run like ordinary unit tests.
    /// </summary>
    [TestClass]
    public class SampleShopArchitectureTests
    {
        private const string Domain = "*.SampleShop.Domain";
        private const string Data = "*.SampleShop.Data";
        private const string Services = "*.SampleShop.Services";
        private const string Web = "*.SampleShop.Web";

        // Load the application once: its main assembly plus everything it references,
        // restricted to our own assemblies by the pattern.
        private static readonly Solution Shop = Solution.Create()
            .FromMainAssembly(typeof(Order).Assembly)
            .Matching("MarkUnit.Examples");

        // --- Layering -------------------------------------------------------------------------

        [TestMethod]
        public void Domain_Should_NotDependOnAnyOtherLayer()
        {
            // Rules are plain C#: loop over the layers instead of writing three rules.
            foreach (var layer in new[] { Data, Services, Web })
            {
                Shop.NoClass().That().IsDeclaredInNamespaceMatching(Domain)
                    .Should().ReferenceNamespacesMatching(layer)
                    .Check();
            }
        }

        [TestMethod]
        public void Services_Should_UseTheDomainInterfaces_NotTheDataLayer()
        {
            Shop.NoClass().That().IsDeclaredInNamespaceMatching(Services)
                .Should().ReferenceNamespacesMatching(Data)
                .Check();
        }

        [TestMethod]
        public void Web_Should_NotUseTheDataLayer()
        {
            // SampleShop contains one deliberate violation (LegacyReportController), so this rule fails.
            // In a real project you would simply call Check() and let the test fail.
            var rule = Shop.NoClass().That().IsDeclaredInNamespaceMatching(Web)
                .Should().ReferenceNamespacesMatching(Data);

            var violation = Assert.ThrowsException<TestNotPassedException>(() => rule.Check());

            // The message repeats the rule and names every offending class:
            StringAssert.Contains(violation.Message, "LegacyReportController");
            Assert.IsFalse(violation.Message.Contains("OrderController,"), violation.Message);
        }

        // --- Placement ------------------------------------------------------------------------

        [TestMethod]
        public void Controllers_Should_LiveInTheWebLayer_AndDeriveFromControllerBase()
        {
            Shop.EachClass().That().HasNameMatching("*Controller")
                .Should().BeDeclaredInNamespaceMatching(Web)
                .And().Be(t => t.BaseType.Name == "ControllerBase")
                .Check();
        }

        [TestMethod]
        public void OnlyTheDataLayer_Should_ContainRepositories()
        {
            // OnlyAClass: no class *outside* the selection may satisfy the assertion.
            Shop.OnlyAClass().That().IsDeclaredInNamespaceMatching(Data)
                .Should().HaveNameMatching("*Repository*")
                .Check();
        }

        [TestMethod]
        public void DomainEntities_Should_LiveInTheDomain()
        {
            Shop.EachClass().That().HasAttribute<DomainEntityAttribute>()
                .Should().BeDeclaredInNamespaceMatching(Domain)
                .Check();
        }

        // --- Naming conventions ---------------------------------------------------------------

        [TestMethod]
        public void Services_Should_ImplementAnInterfaceNamedAfterThem()
        {
            // OrderService : IOrderService
            Shop.EachClass().That().IsDeclaredInNamespaceMatching(Services)
                .Should().ImplementInterface().That().HasNameBasedOnClassName()
                .Check();
        }

        [TestMethod]
        public void Repositories_Should_ImplementTheirDomainInterface()
        {
            // OrderRepository : RepositoryBase, IOrderRepository (declared in the domain)
            Shop.EachClass().That().IsDerivedFrom<RepositoryBase>()
                .Should().HaveNameMatching("*Repository")
                .And().ImplementInterface().That().HasNameBasedOnClassName()
                .And().Is(i => i.Namespace.EndsWith(".SampleShop.Domain"))
                .Check();
        }

        [TestMethod]
        public void Controllers_Should_BeNamedAfterWhatTheyShow()
        {
            // When the vocabulary isn't enough, every check also takes a predicate.
            Shop.EachClass().That().IsDeclaredInNamespaceMatching(Web).And().Is(t => !t.IsAbstract)
                .Should().HaveName(n => n.EndsWith("Controller") && n.Length > "Controller".Length)
                .Check();
        }

        // --- Assemblies -----------------------------------------------------------------------

        [TestMethod]
        public void NoAssembly_Should_AccessTheDatabaseDirectly()
        {
            Shop.NoAssembly().That().HasNameMatching("*")
                .Should().ReferenceAssembliesMatching("System.Data*")
                .Check();
        }
    }
}
