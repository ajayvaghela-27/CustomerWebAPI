using CustomerWebAPI.Interface;
using CustomerWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerWebAPI.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        public readonly IOrderRepository _order; 

        public OrderController(IOrderRepository order)
        {
            _order = order;
        }


        [HttpGet("get-order")]
        public Task<List<Orders>> GetOrders(string itemName)
        {
            return _order.GetOrderList(itemName); 
        }

        [HttpGet("buy-item")]
        public bool Buyitems(string itemName, int quantity)
        {
            bool result = _order.Buyitems(itemName, quantity); 
            return result;
        }

        [HttpPut("like-item")]
        public bool LikeItem(string v = "Shirt")
        {
            _order.Likeitem(v); 
            return true;     
        }

        [HttpPut("dislike-item")]
        public bool DisLikeitem(string item = "T-Shirt")
        {
            _order.DisLikeItem(item); 
            return true;
        }
        
    }
}
