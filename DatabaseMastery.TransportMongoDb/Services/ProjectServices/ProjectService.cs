using AutoMapper;
using DatabaseMastery.TransportMongoDb.Dtos.ProjectDtos;
using DatabaseMastery.TransportMongoDb.Entities;
using DatabaseMastery.TransportMongoDb.Settings;
using MongoDB.Driver;

namespace DatabaseMastery.TransportMongoDb.Services.ProjectServices;

public class ProjectService : IProjectService
{
    private readonly IMongoCollection<Project> _projectCollection;
    private readonly IMapper _mapper;

    public ProjectService(IMapper mapper, IDatabaseSettings databaseSettings)
    {
        _mapper = mapper;
        var client = new MongoClient(databaseSettings.ConnectionString);
        var database = client.GetDatabase(databaseSettings.DatabaseName);
        _projectCollection = database.GetCollection<Project>(databaseSettings.ProjectCollectionName);
    }

    public async Task<List<ResultProjectDto>> GetAllProjectAsync()
    {
        var values = await _projectCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultProjectDto>>(values);
    }

    public async Task CreateProjectAsync(CreateProjectDto createProjectDto)
    {
        var value = _mapper.Map<Project>(createProjectDto);
        await _projectCollection.InsertOneAsync(value);
    }

    public async Task UpdateProjectAsync(UpdateProjectDto updateProjectDto)
    {
        var value = _mapper.Map<Project>(updateProjectDto);
        await _projectCollection.FindOneAndReplaceAsync(x => x.ProjectId == updateProjectDto.ProjectId, value);
    }

    public async Task<GetProjectByIdDto> GetProjectByIdAsync(string id)
    {
        var result = await _projectCollection.Find(x => x.ProjectId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetProjectByIdDto>(result);
    }

    public async Task DeleteProjectAsync(string id)
    {
        await _projectCollection.DeleteOneAsync(x => x.ProjectId == id);
    }
}
