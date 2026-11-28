namespace MarkUnit.Examples.SampleShop.Data
{
    public abstract class RepositoryBase
    {
        private readonly string _connectionString;

        protected RepositoryBase(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected string ConnectionString => _connectionString;
    }
}
