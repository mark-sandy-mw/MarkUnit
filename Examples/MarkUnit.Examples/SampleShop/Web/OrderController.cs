using MarkUnit.Examples.SampleShop.Services;

namespace MarkUnit.Examples.SampleShop.Web
{
    /// <summary>Follows the layering: the web layer only talks to services.</summary>
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public string Show(int id)
        {
            return View(_orderService.GetOrder(id));
        }
    }
}
