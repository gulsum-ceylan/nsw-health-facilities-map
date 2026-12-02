namespace HealthMap.Api.Dtos;
public record FacilityDto(
    int Id,
    string Name,
    string Type,
    string District,
    string Address,
    double Latitude,
    double Longitude);