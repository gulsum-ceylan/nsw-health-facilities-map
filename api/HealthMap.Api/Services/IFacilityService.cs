using HealthMap.Api.Dtos;
using HealthMap.Api.Entities;

namespace HealthMap.Api.Services;

public interface IFacilityService
{
    Task<List<FacilityDto>> GetAllAsync();
    Task<FacilityDto?> GetByIdAsync(int id);
    Task<List<FacilityDto>> GetNearbyAsync(double latitude, double longitude, double radiusKm);
}