namespace Payment.Infra.Databases
{
    public class MongoDbContext
    {
        public string ConnectionString { get; set; } = null!;

        public string DatabaseName { get; set; } = null!;

        public TablesCollection Tables { get; set; } = null!;
    }

    public class TablesCollection {
        public string Payments { get; set; } = null!;
    }
}