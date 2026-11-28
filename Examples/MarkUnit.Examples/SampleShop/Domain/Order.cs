namespace MarkUnit.Examples.SampleShop.Domain
{
    [DomainEntity]
    public class Order
    {
        public Order(int id, decimal total)
        {
            Id = id;
            Total = total;
        }

        public int Id { get; }

        public decimal Total { get; }
    }
}
