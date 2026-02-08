using CustomerWebAPI.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CustomerWebAPI.Models
{
    [BsonCollection("Orders")]
    public class Orders
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; } 
        public string ItemName { get; set; }
        public string Quality { get; set; } 
        public int Quantity { get; set; }    
        public long Likes { get; set; } 
        public long DisLikes { get; set; }

    }
}
