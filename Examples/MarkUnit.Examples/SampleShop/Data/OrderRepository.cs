using MarkUnit.Examples.SampleShop.Domain;

namespace MarkUnit.Examples.SampleShop.Data
{
    public class OrderRepository : RepositoryBase, IOrderRepository
    {
        public OrderRepository(string connectionString) : base(connectionString)
        {
        }

        public Order Find(int id)
        {
            return new Order(id, 0m);
        }
    }
}
