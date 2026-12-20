using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseMastery.TransportMongoDb.Entities;

public class Testimonial
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string TestimonialId { get; set; }
    public string NameSurname { get; set; }
    public string Company { get; set; }
    public int Rating { get; set; }
    public bool IsStatus { get; set; }
    public string ImageUrl { get; set; }
    public string Comment { get; set; }
}
