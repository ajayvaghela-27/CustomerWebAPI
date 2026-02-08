using CustomerWebAPI.Interface;
using CustomerWebAPI.Models;
using CustomerWebAPI.Setting;
using MongoDB.Driver;

namespace CustomerWebAPI.Services
{
    public class OrderRepository : IOrderRepository
    {
        // private readonly IMongoDBContext _customer;

        private readonly IMongoCollection<Orders> _collection;

        //public OrderRepository(IMongoDBContext customer) 
        //{
        //    _customer = customer;
        //}

        public OrderRepository(MongoDBContext order)
        {
            _collection = order.GetCollection<Orders>(); 
        } 

        public async Task<List<Orders>> GetOrderList(string itemName)
        {
            return await _collection.Find(x => x.ItemName == itemName).ToListAsync();
        }

        public bool Buyitems(string itemName, int quantity)
        {
            var itemlist = _collection.Find(x => x.ItemName == itemName).FirstOrDefault();

            if (itemlist.Quantity != 0)
            {
                var update = Builders<Orders>.Update.Set(x => x.Quantity, itemlist.Quantity - quantity);
                _collection.UpdateOne(x => x.ItemName == itemName, update);
                return true;
            }

            return false;
        }

        public bool Likeitem(string itemName)
        {
            var update = Builders<Orders>.Update.Inc(x => x.Likes, 1);
            _collection.UpdateOne(x => x.ItemName == itemName, update);

            return true;
        }

        public bool DisLikeItem(string item)
        {
            var update = Builders<Orders>.Update.Inc(x => x.DisLikes, 1);
            _collection.UpdateOne(x => x.ItemName == item, update);

            return true;
        }


    }
}
