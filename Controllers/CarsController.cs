using CarInsurance.Api.Dtos;
using CarInsurance.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarInsurance.Api.Controllers;

[ApiController]
[Route("api")]
public class CarsController(CarService service) : ControllerBase
{
    private readonly CarService _service = service;

    [HttpGet("cars")]
    public async Task<ActionResult<List<CarDto>>> GetCars()
        => Ok(await _service.ListCarsAsync());

    [HttpGet("cars/{carId:long}/insurance-valid")]
    public async Task<ActionResult<InsuranceValidityResponse>> IsInsuranceValid(long carId, [FromQuery] string date)
    {
        if (!DateOnly.TryParse(date, out var parsed))
            return BadRequest("Invalid date format. Use YYYY-MM-DD.");

        try
        {
            var valid = await _service.IsInsuranceValidAsync(carId, parsed);
            return Ok(new InsuranceValidityResponse(carId, parsed.ToString("yyyy-MM-dd"), valid));
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Car {carId} not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Unexpected server error");
        }
    }

    [HttpPost("cars/{carId:long}/claims")]
    public async Task<ActionResult<ClaimDto>> AddClaim(long carId, [FromBody] CreateClaimDto dto)
    {
        try
        {
            var claim = await _service.AddClaimAsync(carId, dto);
            return CreatedAtAction(nameof(AddClaim), new { carId = carId }, claim);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Car {carId} not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Unexpected server error");
        }
    }

    [HttpGet("cars/{carId:long}/history")]
    public async Task<ActionResult<CarHistoryDto>> GetCarHistory(long carId)
    {
        try
        {
            var history = await _service.GetCarHistoryAsync(carId);
            if (history == null)
                return NotFound($"Car {carId} not found");
            return Ok(history);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Car {carId} not found");
        }
        catch (Exception)
        {
            return StatusCode(500, "Unexpected server error");
        }
    }

}

[ApiController]
    [Route("api/policies")]
    public class PoliciesController(PolicyService service) : ControllerBase
    {
        private readonly PolicyService _service = service;

        [HttpPut("{policyId:long}/status")]
        public async Task<IActionResult> UpdateStatus(long policyId, [FromQuery] string status)
        {
            try
            {
                var policy = await _service.UpdateStatusAsync(policyId, status);
                return Ok(policy);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unexpected error: {ex.Message}");
            }
        }
    }




