using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseMastery.TransportMongoDb.Entities;

public class Question
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string QuestionId { get; set; }
    public string Title { get; set; }
    public int OrderNumber { get; set; }
    public string Answer { get; set; }
    public bool IsStatus { get; set; }
}
