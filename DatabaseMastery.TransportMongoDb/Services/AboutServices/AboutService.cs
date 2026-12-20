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
        value.Features = (createAboutDto.FeaturesText ?? string.Empty)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
        await _aboutCollection.InsertOneAsync(value);
    }

    public async Task UpdateAboutAsync(UpdateAboutDto updateAboutDto)
    {
        var value = _mapper.Map<About>(updateAboutDto);
        value.Features = (updateAboutDto.FeaturesText ?? string.Empty)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
        await _aboutCollection.FindOneAndReplaceAsync(x => x.AboutId == updateAboutDto.AboutId, value);
    }

    public async Task<GetAboutByIdDto> GetAboutByIdAsync(string id)
    {
        var result = await _aboutCollection.Find(x => x.AboutId == id).FirstOrDefaultAsync();
        var value = _mapper.Map<GetAboutByIdDto>(result);
        if (value != null)
        {
            value.FeaturesText = string.Join("\n", result.Features ?? new List<string>());
        }
        return value;
    }

    public async Task DeleteAboutAsync(string id)
    {
        await _aboutCollection.DeleteOneAsync(x => x.AboutId == id);
    }
}
