namespace DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;

public class CreateHowItWorksStepDto
{
    public string Title { get; set; }
    public int OrderNumber { get; set; }
    public string IconUrl { get; set; }
    public string Description { get; set; }
    public bool IsStatus { get; set; }
}
