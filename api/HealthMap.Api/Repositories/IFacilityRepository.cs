using HealthMap.Api.Entities;

namespace HealthMap.Api.Repositories;

public interface IFacilityRepository
{
    Task<List<Facility>> GetAllAsync();
    Task<Facility?> GetByIdAsync(int id);
}