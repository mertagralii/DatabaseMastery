using DatabaseMastery.TransportMongoDb.Dtos.SliderDtos;
using DatabaseMastery.TransportMongoDb.Entities;

namespace DatabaseMastery.TransportMongoDb.Services.SliderServices;

public interface ISliderService
{
    Task<List<ResultSliderDto>> GetAllSliderAsync();
    Task CreateSliderAsync(CreateSliderDto createSliderDto);
    Task UpdateSliderAsync(UpdateSliderDto updateSliderDto);
    Task <GetSliderIdDto>GetSliderByIdAsync(string id);
    Task DeleteSliderAsync(string id);
}