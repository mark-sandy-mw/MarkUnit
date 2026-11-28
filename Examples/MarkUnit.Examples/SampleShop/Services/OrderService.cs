using MarkUnit.Examples.SampleShop.Domain;

namespace MarkUnit.Examples.SampleShop.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orders;

        public OrderService(IOrderRepository orders)
        {
            _orders = orders;
        }

        public Order GetOrder(int id)
        {
            return _orders.Find(id);
        }
    }
}
