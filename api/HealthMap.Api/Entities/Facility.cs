using NetTopologySuite.Geometries;

namespace HealthMap.Api.Entities;

public class Facility
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;      // Hospital, Clinic...
    public string District { get; set; } = string.Empty;  // Local Health District
    public string Address { get; set; } = string.Empty;
    public Point Location { get; set; } = null!;
}