namespace DatabaseMastery.TransportMongoDb.Dtos.AboutDtos;

public class GetAboutByIdDto
{
    public string AboutId { get; set; }
    public string Title { get; set; }
    public string SubTitle { get; set; }
    public string ImageUrl { get; set; }
    public string Description { get; set; }
    public string FeaturesText { get; set; }
    public bool IsStatus { get; set; }
}
