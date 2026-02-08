using CustomerWebAPI.Entity.DTO;
using CustomerWebAPI.Models; 
using MongoDB.Bson;

namespace CustomerWebAPI.Interface
{
    public interface ICustomerRepository
    {
        public Task<List<Customer>> CustomerList();
        public Customer GetCustomer(string userName); 
        public ObjectId AddCustomerDetails(Customer customer); 
        public Task<bool> UpdateCustomer(string customerName, CustomerDto customer);
        public bool RemoveCustomer(string customerName);         
       
    }
}
