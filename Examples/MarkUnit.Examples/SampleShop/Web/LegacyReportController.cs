using MarkUnit.Examples.SampleShop.Data;

namespace MarkUnit.Examples.SampleShop.Web
{
    /// <summary>
    /// A deliberate layering violation: this controller bypasses the services and uses the data layer directly.
    /// <c>SampleShopArchitectureTests.Web_Should_NotUseTheDataLayer</c> shows how MarkUnit reports it.
    /// </summary>
    public class LegacyReportController : ControllerBase
    {
        private readonly OrderRepository _orders = new OrderRepository("Server=legacy");

        public string Report(int id)
        {
            return View(_orders.Find(id));
        }
    }
}
