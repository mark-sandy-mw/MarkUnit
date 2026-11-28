using MarkUnit.Examples.SampleShop.Domain;

namespace MarkUnit.Examples.SampleShop.Services
{
    public interface IOrderService
    {
        Order GetOrder(int id);
    }
}
