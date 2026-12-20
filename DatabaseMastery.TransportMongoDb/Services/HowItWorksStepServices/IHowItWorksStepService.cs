using DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;

namespace DatabaseMastery.TransportMongoDb.Services.HowItWorksStepServices;

public interface IHowItWorksStepService
{
    Task<List<ResultHowItWorksStepDto>> GetAllHowItWorksStepAsync();
    Task CreateHowItWorksStepAsync(CreateHowItWorksStepDto createHowItWorksStepDto);
    Task UpdateHowItWorksStepAsync(UpdateHowItWorksStepDto updateHowItWorksStepDto);
    Task<GetHowItWorksStepByIdDto> GetHowItWorksStepByIdAsync(string id);
    Task DeleteHowItWorksStepAsync(string id);
}
