using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.OfferDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.OfferService;

public class OfferService : IOfferService
{
    private readonly IMongoCollection<Offer>  _offerCollection;
    private readonly IMapper _mapper;

    public OfferService(IMapper mapper, IDatabaseSettings  _databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(_databaseSettings.ConnectionString);
        var database = client.GetDatabase(_databaseSettings.DatabaseName); 
        _offerCollection = database.GetCollection<Offer>(_databaseSettings.OfferCollectionName); 
    }
    
    public async Task<List<ResultOfferDto>> GetAllOfferAsync()
    {

        var values = await _offerCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultOfferDto>>(values);
    }

    public async Task CreateOfferAsync(CreateOfferDto createOfferDto)
    {
        var value = _mapper.Map<Offer>(createOfferDto);
        await _offerCollection.InsertOneAsync(value);
    }

    public async Task UpdateOfferAsync(UpdateOfferDto updateOfferDto)
    {
        var value = _mapper.Map<Offer>(updateOfferDto);
        await _offerCollection.FindOneAndReplaceAsync(x=> x.OfferId == updateOfferDto.OfferId, value);
    }

    public async Task<GetOfferByIdDto> GetOfferByIdAsync(string id)
    {
        var result = await _offerCollection.Find(x => x.OfferId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetOfferByIdDto>(result);
    }

    public async Task DeleteOfferAsync(string id)
    {
        await _offerCollection.DeleteOneAsync(x => x.OfferId == id);
    }
}