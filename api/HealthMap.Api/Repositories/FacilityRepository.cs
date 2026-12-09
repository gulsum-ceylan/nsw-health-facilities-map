using NetTopologySuite.Geometries;
using HealthMap.Api.Data;
using HealthMap.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthMap.Api.Repositories;

public class FacilityRepository(AppDbContext db) : IFacilityRepository
{
    public Task<List<Facility>> GetAllAsync() =>
        db.Facilities
          .AsNoTracking()
          .OrderBy(f => f.Name)
          .ToListAsync();

    public Task<Facility?> GetByIdAsync(int id) =>
        db.Facilities
          .AsNoTracking()
          .FirstOrDefaultAsync(f => f.Id == id);
      
    public Task<List<Facility>> GetNearbyAsync(Point location, double radiusMeters) =>
        db.Facilities
          .AsNoTracking()
          .Where(f => f.Location.Distance(location) <= radiusMeters)
          .OrderBy(f => f.Location.Distance(location))
          .ToListAsync();
}