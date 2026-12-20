using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.QuestionDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.QuestionServices;

public class QuestionService : IQuestionService
{
    private readonly IMongoCollection<Question> _questionCollection;
    private readonly IMapper _mapper;

    public QuestionService(IMapper mapper, IDatabaseSettings databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(databaseSettings.ConnectionString);
        var database = client.GetDatabase(databaseSettings.DatabaseName);
        _questionCollection = database.GetCollection<Question>(databaseSettings.QuestionCollectionName);
    }

    public async Task<List<ResultQuestionDto>> GetAllQuestionAsync()
    {
        var values = await _questionCollection.Find(x => true).SortBy(x => x.OrderNumber).ToListAsync();
        return _mapper.Map<List<ResultQuestionDto>>(values);
    }

    public async Task CreateQuestionAsync(CreateQuestionDto createQuestionDto)
    {
        var value = _mapper.Map<Question>(createQuestionDto);
        await _questionCollection.InsertOneAsync(value);
    }

    public async Task UpdateQuestionAsync(UpdateQuestionDto updateQuestionDto)
    {
        var value = _mapper.Map<Question>(updateQuestionDto);
        await _questionCollection.FindOneAndReplaceAsync(x => x.QuestionId == updateQuestionDto.QuestionId, value);
    }

    public async Task<GetQuestionByIdDto> GetQuestionByIdAsync(string id)
    {
        var result = await _questionCollection.Find(x => x.QuestionId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetQuestionByIdDto>(result);
    }

    public async Task DeleteQuestionAsync(string id)
    {
        await _questionCollection.DeleteOneAsync(x => x.QuestionId == id);
    }
}
