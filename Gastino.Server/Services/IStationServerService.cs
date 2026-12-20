using Gastino.Models;

namespace Gastino.Server.Services;
public interface IStationServerService
{
    Task<List<GasStationDto>> GetAllStationsAsync(string? fuelType = null, CancellationToken ct = default);
    Task<GasStationDto?> GetStationByIdAsync(string id, CancellationToken ct = default);
    Task<(bool Success, string? Error)> ReportFuelPriceAsync(PriceReportRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error)> SubmitReviewAsync(ReviewRequest request, CancellationToken ct = default);
}