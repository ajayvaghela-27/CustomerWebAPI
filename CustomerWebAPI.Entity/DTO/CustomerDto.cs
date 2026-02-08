using CustomerWebAPI.Models;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerWebAPI.Entity.DTO
{
    public class CustomerDto
    {
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!;
        public string DOB { get; set; }
        public string? Gender { get; set; }
        public string? MobileNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public List<Address> Address { get; set; } = new List<Address>();
 
    }
}
