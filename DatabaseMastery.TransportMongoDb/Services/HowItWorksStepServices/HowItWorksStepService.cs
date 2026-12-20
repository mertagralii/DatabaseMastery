using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.HowItWorksStepDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.HowItWorksStepServices;

public class HowItWorksStepService : IHowItWorksStepService
{
    private readonly IMongoCollection<HowItWorksStep> _howItWorksStepCollection;
    private readonly IMapper _mapper;

    public HowItWorksStepService(IMapper mapper, IDatabaseSettings databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(databaseSettings.ConnectionString);
        var database = client.GetDatabase(databaseSettings.DatabaseName);
        _howItWorksStepCollection = database.GetCollection<HowItWorksStep>(databaseSettings.HowItWorksStepCollectionName);
    }

    public async Task<List<ResultHowItWorksStepDto>> GetAllHowItWorksStepAsync()
    {
        var values = await _howItWorksStepCollection.Find(x => true).SortBy(x => x.OrderNumber).ToListAsync();
        return _mapper.Map<List<ResultHowItWorksStepDto>>(values);
    }

    public async Task CreateHowItWorksStepAsync(CreateHowItWorksStepDto createHowItWorksStepDto)
    {
        var value = _mapper.Map<HowItWorksStep>(createHowItWorksStepDto);
        await _howItWorksStepCollection.InsertOneAsync(value);
    }

    public async Task UpdateHowItWorksStepAsync(UpdateHowItWorksStepDto updateHowItWorksStepDto)
    {
        var value = _mapper.Map<HowItWorksStep>(updateHowItWorksStepDto);
        await _howItWorksStepCollection.FindOneAndReplaceAsync(x => x.HowItWorksStepId == updateHowItWorksStepDto.HowItWorksStepId, value);
    }

    public async Task<GetHowItWorksStepByIdDto> GetHowItWorksStepByIdAsync(string id)
    {
        var result = await _howItWorksStepCollection.Find(x => x.HowItWorksStepId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetHowItWorksStepByIdDto>(result);
    }

    public async Task DeleteHowItWorksStepAsync(string id)
    {
        await _howItWorksStepCollection.DeleteOneAsync(x => x.HowItWorksStepId == id);
    }
}
