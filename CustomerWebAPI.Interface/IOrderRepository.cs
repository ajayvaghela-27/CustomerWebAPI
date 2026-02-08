using CustomerWebAPI.Models;

namespace CustomerWebAPI.Interface
{
    public interface IOrderRepository
    {
        Task<List<Orders>> GetOrderList(string itemName);
        bool Buyitems(string itemName, int quantity);
        bool Likeitem(string item);
        bool DisLikeItem(string item); 

    }
}
