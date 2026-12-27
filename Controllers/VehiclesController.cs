using System.Security.Claims;
using Car_House.DTOs;
using Car_House.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Car_House.Controllers;

[Authorize]
[Route("api/vehicles")]
[ApiController]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
        this.vehicleService = vehicleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetVehicles()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var vehicles = await vehicleService.GetVehiclesAsync(userId);
            return Ok(vehicles);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetVehicleById(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var vehicle = await vehicleService.GetVehicleByIdAsync(userId, id);
            return Ok(vehicle);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddVehicle([FromBody] AddVehicleDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var created = await vehicleService.AddVehicleAsync(userId, dto);
            return CreatedAtAction(nameof(GetVehicleById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateVehicle(Guid id, [FromBody] UpdateVehicleDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var updated = await vehicleService.UpdateVehicleAsync(userId, id, dto);
            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/default")]
    public async Task<IActionResult> SetDefaultVehicle(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var updated = await vehicleService.SetDefaultVehicleAsync(userId, id);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVehicle(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await vehicleService.DeleteVehicleAsync(userId, id);
            return Ok(new { message = "Vehicle deleted successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    private bool TryGetUserId(out Guid userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out userId);
    }
}
