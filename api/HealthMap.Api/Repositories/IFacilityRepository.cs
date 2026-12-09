using NetTopologySuite.Geometries;
using HealthMap.Api.Entities;

namespace HealthMap.Api.Repositories;

public interface IFacilityRepository
{
    Task<List<Facility>> GetAllAsync();
    Task<Facility?> GetByIdAsync(int id);
    Task<List<Facility>> GetNearbyAsync(Point location, double radiusMeters);
}