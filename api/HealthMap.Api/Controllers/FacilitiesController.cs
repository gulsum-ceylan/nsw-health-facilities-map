using HealthMap.Api.Dtos;
using HealthMap.Api.Entities;
using HealthMap.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthMap.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacilitiesController(IFacilityService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<FacilityDto>>> GetAll()
    {
      var facilities = await service.GetAllAsync();
      return Ok(facilities);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FacilityDto>>GetById(int id)
  {
     var facility = await service.GetByIdAsync(id);
     
     if (facility is null)
       return NotFound();
     
     return Ok(facility);
  }
  [HttpGet("nearby")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<List<FacilityDto>>> GetNearby(
    [FromQuery] double lat,
    [FromQuery] double lng,
    [FromQuery] double radiusKm=5)
  {
    if (lat < -90 || lat > 90 || lng < -180 || lng > 180)
      return BadRequest("Latitude must be between -90 and 90, longitude between -180 and 180.");
  
    if(radiusKm <=0 || radiusKm >100)
      return BadRequest("radiusKm must be greater than 0 and at most 100.");

      var facilities = await service.GetNearbyAsync(lat, lng, radiusKm);
      return Ok(facilities);
  }

  
}