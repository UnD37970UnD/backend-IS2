using Microsoft.AspNetCore.Mvc;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationDto>>> GetAll()
    {
        var locations = await _locationService.GetAllAsync();
        return Ok(locations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationDto>> GetById(int id)
    {
        var location = await _locationService.GetByIdAsync(id);
        if (location == null)
            return NotFound();

        return Ok(location);
    }

    [HttpPost]
    public async Task<ActionResult<LocationDto>> Create(CreateLocationDto dto)
    {
        var location = await _locationService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = location.Id }, location);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationDto>> Update(int id, UpdateLocationDto dto)
    {
        var location = await _locationService.UpdateAsync(id, dto);
        if (location == null)
            return NotFound();

        return Ok(location);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _locationService.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
