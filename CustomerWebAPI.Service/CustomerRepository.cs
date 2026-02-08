
using CustomerWebAPI.Entity.DTO;
using CustomerWebAPI.Interface;
using CustomerWebAPI.Models;
using CustomerWebAPI.Setting;
using MongoDB.Bson;
using MongoDB.Driver;


namespace CustomerWebAPI.Services
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IMongoCollection<Customer> _collection; 

        public CustomerRepository(MongoDBContext customer)
        {
            _collection = customer.GetCollection<Customer>(); 
        }

        public async Task<List<Customer>> CustomerList()
        {
            try
            {
                ProjectionDefinition<Customer> projection = Builders<Customer>.Projection.Exclude(x => x.IsDeleted)
                        .Exclude(x => x.CreatedBy).Exclude(x => x.CreatedDate).Exclude(x => x.Id);

                var result = await _collection.Find(x => x.IsDeleted == false).Project<Customer>(projection).ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Customer GetCustomer(string userName)
        {
            try
            {
                ProjectionDefinition<Customer> projection = Builders<Customer>.Projection
                    .Exclude(x => x.IsDeleted).Exclude(x => x.CreatedBy).Exclude(x => x.CreatedDate);

                var tempData = _collection.Find(x => x.UserName == userName && x.IsDeleted == false).Project<Customer>(projection).FirstOrDefault();

                if (tempData != null)
                {
                    return tempData;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return null; 
        }

        public async Task<bool> UpdateCustomer(string userName, CustomerDto customer)
        {
            try
            {
                var tempData = _collection.Find(x => x.UserName == userName).FirstOrDefault();
                var result = new Customer()
                {
                    Id = tempData.Id,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    MobileNumber = customer.MobileNumber,
                    UserName = customer.UserName.ToLower(),   
                    Password = customer.Password,   
                    Gender = customer.Gender,
                    DOB = customer.DOB,
                    Email = customer.Email,
                    Address = customer.Address,
                    IsDeleted = tempData.IsDeleted,
                    CreatedBy = tempData.CreatedBy,
                    CreatedDate = tempData.CreatedDate,
                    ModifiedBy = 1,
                    ModifiedDate = DateTime.Now,
                    Count =  tempData.Count 
                };

                await _collection.ReplaceOneAsync(cus => cus.UserName == userName, result);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ObjectId AddCustomerDetails(Customer customers)
        {
            try
            {
                _collection.InsertOneAsync(customers);
                return customers.Id;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool RemoveCustomer(string userName)
        {
            try
            {
                var update = Builders<Customer>.Update.Inc(x => x.Count, 1).Set(x => x.IsDeleted, true); 
                _collection.UpdateOne(z => z.UserName == userName,  update);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
