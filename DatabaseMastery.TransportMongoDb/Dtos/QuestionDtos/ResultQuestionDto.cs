namespace DatabaseMastery.TransportMongoDb.Dtos.QuestionDtos;

public class ResultQuestionDto
{
    public string QuestionId { get; set; }
    public string Title { get; set; }
    public int OrderNumber { get; set; }
    public string Answer { get; set; }
    public bool IsStatus { get; set; }
}
