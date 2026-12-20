using Gastino.Models;
using Microsoft.AspNetCore.Mvc;
using Gastino.Server.Services;

namespace Gastino.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StationsController(IStationServerService stationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GasStationDto>>> GetStations(
        [FromQuery] string? fuelType,
        CancellationToken ct)
    {
        var stations = await stationService.GetAllStationsAsync(fuelType, ct);
        return Ok(stations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GasStationDto>> GetStation(string id, CancellationToken ct)
    {
        var station = await stationService.GetStationByIdAsync(id, ct);
        return station is null ? NotFound() : Ok(station);
    }

    [HttpPost("{id}/price-reports")]
    public async Task<IActionResult> ReportPrice(
        string id,
        [FromBody] PriceReportRequest request,
        CancellationToken ct)
    {
        var normalizedRequest = new PriceReportRequest
        {
            StationId = id,
            FuelType = request.FuelType,
            PricePerLiter = request.PricePerLiter
        };
        var (success, error) = await stationService.ReportFuelPriceAsync(normalizedRequest, ct);

        if (!success)
            return BadRequest(new { message = error });

        return Ok(new { message = "Cena została zaktualizowana." });
    }

    [HttpPost("{id}/reviews")]
    public async Task<IActionResult> SubmitReview(
        string id,
        [FromBody] ReviewRequest request,
        CancellationToken ct)
    {
        var normalizedRequest = new ReviewRequest
        {
            StationId = id,
            Author = request.Author,
            Rating = request.Rating,
            Comment = request.Comment
        };
        var (success, error) = await stationService.SubmitReviewAsync(normalizedRequest, ct);

        if (!success)
            return BadRequest(new { message = error });

        return Ok(new { message = "Recenzja została dodana." });
    }
}