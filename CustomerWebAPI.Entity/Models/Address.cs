using System.ComponentModel.DataAnnotations;

namespace CustomerWebAPI.Models
{
    public class Address
    {
        public int FlatNo { get; set; } 
        public string LandMark { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
    }
}
