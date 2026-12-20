using Gastino.Models;

namespace Gastino.Client.Services
{
    public interface IGasStationService
    {
        Task<List<GasStationDto>> GetStationsAsync();
        Task<GasStationDto?> GetStationByIdAsync(string id);
        Task<bool> ReportFuelPriceAsync(PriceReportRequest request);
        Task<bool> SubmitReviewAsync(ReviewRequest request);
    }
}
