namespace MarkUnit.Examples.SampleShop.Domain
{
    /// <summary>The domain defines what it needs; the data layer implements it.</summary>
    public interface IOrderRepository
    {
        Order Find(int id);
    }
}
