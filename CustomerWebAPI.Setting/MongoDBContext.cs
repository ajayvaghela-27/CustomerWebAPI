using Microsoft.Extensions.Options;
using MongoDB.Driver;
using CustomerWebAPI.Entity;
using CustomerWebAPI.Models;
using CustomerWebAPI.Interface;


namespace CustomerWebAPI.Setting
{
    public class MongoDBContext 
    {
        private readonly IMongoDatabase _database;

        public MongoDBContext(IOptions<MongoDBSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            _database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<T> GetCollection<T>()
        {
            var collectionName = GetCollectionName(typeof(T));
            return _database.GetCollection<T>(collectionName);
        }

        private static string GetCollectionName(Type type)
        {
            var getCollection = (BsonCollectionAttribute)Attribute.GetCustomAttribute(type, typeof(BsonCollectionAttribute));
            return getCollection?.CollectionName ?? type.Name.ToLower();
        }
    }
}
