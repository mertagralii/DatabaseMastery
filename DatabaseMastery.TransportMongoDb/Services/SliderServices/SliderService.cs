using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.SliderDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.SliderServices;

public class SliderService : ISliderService
{
    private readonly IMongoCollection<Slider> _sliderCollection;
    private readonly IMapper _mapper;

    public SliderService(IMapper mapper, IDatabaseSettings  _databaseSettings)
    {
        _mapper = mapper;
        // 3 Katmanlı gidiyoruz ( Önce veritabanı erişimimiz --> Veritabanımız --> Onun içindeki tablo
        var client = new MongoClient(_databaseSettings.ConnectionString); // MongoDB'nin ConnectionURL'sine eriştim
        var database = client.GetDatabase(_databaseSettings.DatabaseName); // Connection'unumuzdaki veritabanımıza erişiyoruz
        _sliderCollection = database.GetCollection<Slider>(_databaseSettings.SliderCollectionName); // Database aracılığı ile tabloya gittim
    }
    public async Task<List<ResultSliderDto>> GetAllSliderAsync()
    {
        var values = await _sliderCollection.Find(x => true).ToListAsync(); // Find(x => true) == benim herhangi bir şartım yok hepsini getir anlamına geliyor
        return _mapper.Map<List<ResultSliderDto>>(values);
    }

    public async Task CreateSliderAsync(CreateSliderDto createSliderDto)
    {
        var value = _mapper.Map<Slider>(createSliderDto);
        await _sliderCollection.InsertOneAsync(value);
        
    }

    public async Task UpdateSliderAsync(UpdateSliderDto updateSliderDto)
    {
        var value = _mapper.Map<Slider>(updateSliderDto);
        await _sliderCollection.FindOneAndReplaceAsync(x=> x.SliderId == updateSliderDto.SliderId, value);
        
    }

    public async Task<GetSliderIdDto> GetSliderByIdAsync(string id)
    {
        var result = await _sliderCollection.Find(x => x.SliderId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetSliderIdDto>(result);
    }

    public async Task DeleteSliderAsync(string id)
    {
        await _sliderCollection.DeleteOneAsync(x => x.SliderId == id);
    }
}