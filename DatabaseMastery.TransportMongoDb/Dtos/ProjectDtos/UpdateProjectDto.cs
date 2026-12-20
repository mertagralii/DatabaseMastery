namespace DatabaseMastery.TransportMongoDb.Dtos.ProjectDtos;

public class UpdateProjectDto
{
    public string ProjectId { get; set; }
    public string Title { get; set; }
    public bool IsStatus { get; set; }
    public string ImageUrl { get; set; }
    public string Description { get; set; }
}
