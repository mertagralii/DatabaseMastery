using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.ProjectDtos;
using DatabaseMastery.TransportMongoDb.Dtos.TestimonialDtos;
using DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;
using DatabaseMastery.TransportMongoDb.Dtos.GetInTouchDtos;
using DatabaseMastery.TransportMongoDb.Dtos.AboutDtos;
using DatabaseMastery.TransportMongoDb.Dtos.BrandDtos;
using DatabaseMastery.TransportMongoDb.Dtos.OfferDtos;
using DatabaseMastery.TransportMongoDb.Dtos.SliderDtos;
using DatabaseMastery.TransportMongoDb.Entities;

namespace DatabaseMastery.TransportMongoDb.Mapper;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<Slider, ResultSliderDto>().ReverseMap();
        CreateMap<Slider, CreateSliderDto>().ReverseMap();
        CreateMap<Slider, UpdateSliderDto>().ReverseMap();
        CreateMap<Slider, GetSliderIdDto>().ReverseMap();
        
        CreateMap<Brand, ResultBrandDto>().ReverseMap();
        CreateMap<Brand, CreateBrandDto>().ReverseMap();
        CreateMap<Brand, UpdateBrandDto>().ReverseMap();
        CreateMap<Brand, GetBrandByIdDto>().ReverseMap();
        
        CreateMap<Offer, ResultOfferDto>().ReverseMap();
        CreateMap<Offer, CreateOfferDto>().ReverseMap();
        CreateMap<Offer, UpdateOfferDto>().ReverseMap();
        CreateMap<Offer, GetOfferByIdDto>().ReverseMap();

        CreateMap<About, ResultAboutDto>().ReverseMap();
        CreateMap<CreateAboutDto, About>()
            .ForMember(dest => dest.Features, opt => opt.MapFrom((src, dest) => SplitLines(src.FeaturesText)));
        CreateMap<UpdateAboutDto, About>()
            .ForMember(dest => dest.Features, opt => opt.MapFrom((src, dest) => SplitLines(src.FeaturesText)));
        CreateMap<About, GetAboutByIdDto>()
            .ForMember(dest => dest.FeaturesText, opt => opt.MapFrom((src, dest) => string.Join("\n", src.Features ?? new List<string>())));

        CreateMap<GetInTouch, ResultGetInTouchDto>().ReverseMap();
        CreateMap<GetInTouch, CreateGetInTouchDto>().ReverseMap();
        CreateMap<GetInTouch, UpdateGetInTouchDto>().ReverseMap();
        CreateMap<GetInTouch, GetGetInTouchByIdDto>().ReverseMap();

        CreateMap<HowItWorksStep, ResultHowItWorksStepDto>().ReverseMap();
        CreateMap<HowItWorksStep, CreateHowItWorksStepDto>().ReverseMap();
        CreateMap<HowItWorksStep, UpdateHowItWorksStepDto>().ReverseMap();
        CreateMap<HowItWorksStep, GetHowItWorksStepByIdDto>().ReverseMap();

        CreateMap<Testimonial, ResultTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, GetTestimonialByIdDto>().ReverseMap();

        CreateMap<Project, ResultProjectDto>().ReverseMap();
        CreateMap<Project, CreateProjectDto>().ReverseMap();
        CreateMap<Project, UpdateProjectDto>().ReverseMap();
        CreateMap<Project, GetProjectByIdDto>().ReverseMap();

    }

    private static List<string> SplitLines(string text)
    {
        return (text ?? string.Empty)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
    }

}