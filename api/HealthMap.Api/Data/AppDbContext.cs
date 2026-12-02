using HealthMap.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthMap.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Facility> Facilities => Set<Facility> ();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Facility>(e =>
        {
         e.Property(f => f.Name).HasMaxLength(200).IsRequired();
         e.Property(f => f.Type).HasMaxLength(50);
         e.Property(f => f.District).HasMaxLength(100);
         e.Property(f => f.Address).HasMaxLength(200); 
         e.Property(f => f.Location).HasColumnType("geography");
        });
    }
}