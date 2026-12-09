using HealthMap.Api.Dtos;
using HealthMap.Api.Entities;
using HealthMap.Api.Repositories;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace HealthMap.Api.Services;


public class FacilityService(IFacilityRepository repository) : IFacilityService
{
    private static readonly GeometryFactory  Factory= 
      NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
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

         public async Task<List<FacilityDto>> GetNearbyAsync(double latitude, double longitude,double radiusKm)
    {
        var location = Factory.CreatePoint(new Coordinate(longitude, latitude));
        var facilities = await repository.GetNearbyAsync(location, radiusKm * 1000);
        return facilities.Select(ToDto).ToList();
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