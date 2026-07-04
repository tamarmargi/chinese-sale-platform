using CatalogService.Models;
using MongoDB.Driver;

namespace CatalogService.Data
{
    public class CatalogDbContext
    {
        private readonly IMongoDatabase _database;

        public CatalogDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("CatalogDb"));
            _database = client.GetDatabase("CatalogDb");
        }

        public IMongoCollection<Gift> Gifts => _database.GetCollection<Gift>("Gifts");
        public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Categories");
        public IMongoCollection<Donor> Donors => _database.GetCollection<Donor>("Donors");
    }
}
