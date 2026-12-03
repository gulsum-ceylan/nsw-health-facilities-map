using HealthMap.Api.Dtos;
using HealthMap.Api.Entities;
using HealthMap.Api.Repositories;

namespace HealthMap.Api.Services;


public class FacilityService(IFacilityRepository repository) : IFacilityService
{
    public async Task<List<FacilityDto>> GetAllAsync()
    {
        var facilities = await repository.GetAllAsync();
        return facilities.Select(ToDto).ToList();
        
    }
        public async Task<FacilityDto?> GetByIdAsync(int id)
    {
        var facility = await repository.GetByIdAsync(id);
        return facility is null ? null : ToDto(facility);
    }

     private static FacilityDto ToDto(Facility f) => new(
            f.Id,
            f.Name,
            f.Type,
            f.District,
            f.Address,
            f.Location.Y,
            f.Location.X);
}