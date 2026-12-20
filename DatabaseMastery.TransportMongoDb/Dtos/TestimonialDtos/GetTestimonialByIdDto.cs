namespace DatabaseMastery.TransportMongoDb.Dtos.TestimonialDtos;

public class GetTestimonialByIdDto
{
    public string TestimonialId { get; set; }
    public string NameSurname { get; set; }
    public string Company { get; set; }
    public int Rating { get; set; }
    public bool IsStatus { get; set; }
    public string ImageUrl { get; set; }
    public string Comment { get; set; }
}
