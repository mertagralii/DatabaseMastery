namespace DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;

public class GetHowItWorksStepByIdDto
{
    public string HowItWorksStepId { get; set; }
    public string Title { get; set; }
    public int OrderNumber { get; set; }
    public string IconUrl { get; set; }
    public string Description { get; set; }
    public bool IsStatus { get; set; }
}
