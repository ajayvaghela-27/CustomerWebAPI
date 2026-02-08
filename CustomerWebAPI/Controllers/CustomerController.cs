using CustomerWebAPI.Entity.DTO;
using CustomerWebAPI.Interface;
using CustomerWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace CustomerWebAPI.Controllers
{
  
    [Route("[controller]")]
    [ApiController]

    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customer;

        public CustomerController(ICustomerRepository customer)
        {
            _customer = customer;
        }

        [Authorize]
        [HttpGet("get-customers-list")]
        public async Task<List<Customer>> GetAllCustomer()
        {
            try
            {
                var result =  await _customer.CustomerList();
                return result;  

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message); 
            }
        }

        [HttpGet("get-customer-by-username/{userName}")]
        public Task<Customer> GetCustomer(string userName)
        {
            try
            {
                var result = _customer.GetCustomer(userName);
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("add-customer")]
        public ObjectId AddCustomer([FromBody] Customer customerModel)
        {
            try
            {
                var tempData = _customer.GetCustomer(customerModel.UserName);

                if (tempData != null)
                {
                    return tempData.Id;
                }

                var customerId = _customer.AddCustomerDetails(customerModel);
                return customerId;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("update-customer/{userName}")]
        public async Task<bool> UpdateCustomer(string userName, CustomerDto customer)
        {
            try
            {
                var queryCustomer = _customer.GetCustomer(userName);
                if (queryCustomer != null)
                {
                    bool result = await _customer.UpdateCustomer(userName, customer); 
                    return result;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return false;
        }


        [HttpDelete("remove-customer/{userName}")]
        public bool CustomerRemove(string userName)
        {
            try
            {
                var queryCustomer = _customer.GetCustomer(userName);
                if (queryCustomer != null)
                {
                    _customer.RemoveCustomer(userName);
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return false;
        }
    }
}
