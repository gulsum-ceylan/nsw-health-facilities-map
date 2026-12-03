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
}