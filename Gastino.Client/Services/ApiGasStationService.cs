using System.Net;
using System.Net.Http.Json;
using Gastino.Models;

namespace Gastino.Client.Services;

public class ApiGasStationService(HttpClient httpClient) : IGasStationService
{
    public async Task<List<GasStationDto>> GetStationsAsync()
    {
        var stations = await httpClient.GetFromJsonAsync<List<GasStationDto>>("api/stations");
        return stations ?? [];
    }

    public async Task<GasStationDto?> GetStationByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        var response = await httpClient.GetAsync($"api/stations/{Uri.EscapeDataString(id)}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GasStationDto>();
    }

    public async Task<bool> ReportFuelPriceAsync(PriceReportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StationId))
            return false;

        var url = $"api/stations/{Uri.EscapeDataString(request.StationId)}/price-reports";
        var response = await httpClient.PostAsJsonAsync(url, request);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SubmitReviewAsync(ReviewRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StationId))
            return false;

        var url = $"api/stations/{Uri.EscapeDataString(request.StationId)}/reviews";
        var response = await httpClient.PostAsJsonAsync(url, request);

        return response.IsSuccessStatusCode;
    }
}
