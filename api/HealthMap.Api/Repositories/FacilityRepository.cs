using HealthMap.Api.Data;
using HealthMap.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthMap.Api.Repositories;

public interface IFacilityRepository
{
    Task<List<Facility>> GetAllAsync();
}

public class FacilityRepository(AppDbContext db) : IFacilityRepository
{
    public Task<List<Facility>> GetAllAsync() =>
    db.Facilities
    .AsNoTracking()
    .OrderBy(f => f.Name)
    .ToListAsync();
}