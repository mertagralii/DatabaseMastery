using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.AboutDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.AboutServices;

public class AboutService : IAboutService
{
    private readonly IMongoCollection<About> _aboutCollection;
    private readonly IMapper _mapper;

    public AboutService(IMapper mapper, IDatabaseSettings databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(databaseSettings.ConnectionString);
        var database = client.GetDatabase(databaseSettings.DatabaseName);
        _aboutCollection = database.GetCollection<About>(databaseSettings.AboutCollectionName);
    }

    public async Task<List<ResultAboutDto>> GetAllAboutAsync()
    {
        var values = await _aboutCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultAboutDto>>(values);
    }

    public async Task CreateAboutAsync(CreateAboutDto createAboutDto)
    {
        var value = _mapper.Map<About>(createAboutDto);
        await _aboutCollection.InsertOneAsync(value);
    }

    public async Task UpdateAboutAsync(UpdateAboutDto updateAboutDto)
    {
        var value = _mapper.Map<About>(updateAboutDto);
        await _aboutCollection.FindOneAndReplaceAsync(x => x.AboutId == updateAboutDto.AboutId, value);
    }

    public async Task<GetAboutByIdDto> GetAboutByIdAsync(string id)
    {
        var result = await _aboutCollection.Find(x => x.AboutId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetAboutByIdDto>(result);
    }

    public async Task DeleteAboutAsync(string id)
    {
        await _aboutCollection.DeleteOneAsync(x => x.AboutId == id);
    }
}
