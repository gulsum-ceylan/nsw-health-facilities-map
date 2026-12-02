using HealthMap.Api.Dtos;
using HealthMap.Api.Repositories;

namespace HealthMap.Api.Services;

public interface IFacilityService
{
    Task<List<FacilityDto>> GetAllAsync();
}

public class FacilityService(IFacilityRepository repository) : IFacilityService
{
    public async Task<List<FacilityDto>> GetAllAsync()
    {
        var facilities = await repository.GetAllAsync();
        return facilities
        .Select(f => new FacilityDto(
            f.Id,
            f.Name,
            f.Type,
            f.District,
            f.Address,
            f.Location.Y,
            f.Location.X))
        .ToList();
    }
}