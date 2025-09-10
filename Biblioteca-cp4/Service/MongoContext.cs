using Biblioteca_cp4.Models;
using MongoDB.Driver;

namespace Biblioteca_cp4.Service
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;

        public MongoContext(IMongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _database = client.GetDatabase(settings.DatabaseName);
        }

        public IMongoCollection<Book> Books(string collectionName) =>
            _database.GetCollection<Book>(collectionName);
    }
}
