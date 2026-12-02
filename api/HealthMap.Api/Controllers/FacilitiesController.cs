using HealthMap.Api.Dtos;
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
}