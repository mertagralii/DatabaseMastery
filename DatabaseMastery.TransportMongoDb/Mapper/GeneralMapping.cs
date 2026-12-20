using AutoMapper;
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
        
    }
    
}