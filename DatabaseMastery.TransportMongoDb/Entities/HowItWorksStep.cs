using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseMastery.TransportMongoDb.Entities;

public class HowItWorksStep
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string HowItWorksStepId { get; set; }
    public string Title { get; set; }
    public int OrderNumber { get; set; }
    public string IconUrl { get; set; }
    public string Description { get; set; }
    public bool IsStatus { get; set; }
}
