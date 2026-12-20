using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.GetInTouchDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.GetInTouchServices;

public class GetInTouchService : IGetInTouchService
{
    private readonly IMongoCollection<GetInTouch> _getInTouchCollection;
    private readonly IMapper _mapper;

    public GetInTouchService(IMapper mapper, IDatabaseSettings databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(databaseSettings.ConnectionString);
        var database = client.GetDatabase(databaseSettings.DatabaseName);
        _getInTouchCollection = database.GetCollection<GetInTouch>(databaseSettings.GetInTouchCollectionName);
    }

    public async Task<List<ResultGetInTouchDto>> GetAllGetInTouchAsync()
    {
        var values = await _getInTouchCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultGetInTouchDto>>(values);
    }

    public async Task CreateGetInTouchAsync(CreateGetInTouchDto createGetInTouchDto)
    {
        var value = _mapper.Map<GetInTouch>(createGetInTouchDto);
        await _getInTouchCollection.InsertOneAsync(value);
    }

    public async Task UpdateGetInTouchAsync(UpdateGetInTouchDto updateGetInTouchDto)
    {
        var value = _mapper.Map<GetInTouch>(updateGetInTouchDto);
        await _getInTouchCollection.FindOneAndReplaceAsync(x => x.GetInTouchId == updateGetInTouchDto.GetInTouchId, value);
    }

    public async Task<GetGetInTouchByIdDto> GetGetInTouchByIdAsync(string id)
    {
        var result = await _getInTouchCollection.Find(x => x.GetInTouchId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetGetInTouchByIdDto>(result);
    }

    public async Task DeleteGetInTouchAsync(string id)
    {
        await _getInTouchCollection.DeleteOneAsync(x => x.GetInTouchId == id);
    }
}
