using CustomerWebAPI.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace CustomerWebAPI.Models
{
    [BsonCollection("customerDetails")]
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public ObjectId Id { get;  set; }
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!; 
        public string? DOB {  get; set; }  
        public string? Gender { get; set; }    
        public string? MobileNumber { get; set; } = null!;
        public string? Email { get; set; } 
        public string? UserName { get; set; }
        public string? Password { get; set; } 
        public List<Address> Address { get; set; } = new List<Address>();
        [JsonIgnore]
        public bool IsDeleted { get { return false; } set { } }
        [JsonIgnore]
        public int CreatedBy { get { return 1; } set { } }
        [JsonIgnore]
        public DateTime CreatedDate { get { return DateTime.Now; }  set { } }
        [JsonIgnore]
        public int ModifiedBy { get; set; }
        [JsonIgnore]
        public DateTime ModifiedDate { get; set; }
        [JsonIgnore]
        public int Count { get; set; }
    }
}
