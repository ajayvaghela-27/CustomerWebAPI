using CustomerWebAPI.Models;
using MongoDB.Driver;


namespace CustomerWebAPI.Interface
{
    public interface IMongoDBContext
    {
        IMongoCollection<Customer> customerDetails { get; }
        IMongoCollection<Orders> orderList { get; }
    }
}
