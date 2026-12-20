using Gastino.Server.Data;
using Gastino.Models;
using Gastino.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gastino.Server.Services;

public class StationServerService(GastinoDbContext db) : IStationServerService
{
    private static readonly HashSet<string> AllowedFuels =
        new(StringComparer.OrdinalIgnoreCase) { "PB95", "PB98", "ON", "LPG" };

    public async Task<List<GasStationDto>> GetAllStationsAsync(string? fuelType = null, CancellationToken ct = default)
    {
        var stations = await db.GasStations
            .AsNoTracking()
            .Include(s => s.FuelPrices)
            .Include(s => s.Reviews)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

        return stations.Select(s => MapToDto(s, fuelType)).ToList();
    }

    public async Task<GasStationDto?> GetStationByIdAsync(string id, CancellationToken ct = default)
    {
        var station = await db.GasStations
            .AsNoTracking()
            .Include(s => s.FuelPrices)
            .Include(s => s.Reviews)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        return station is null ? null : MapToDto(station);
    }

    public async Task<(bool Success, string? Error)> ReportFuelPriceAsync(
        PriceReportRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.StationId))
            return (false, "Brak identyfikatora stacji.");

        if (!AllowedFuels.Contains(request.FuelType))
            return (false, "Nieobsługiwany rodzaj paliwa.");

        if (request.PricePerLiter is null or <= 0m or > 25m)
            return (false, "Cena za litr musi mieścić się w zakresie od 0,01 zł do 25,00 zł.");

        var station = await db.GasStations
            .Include(s => s.FuelPrices)
            .FirstOrDefaultAsync(s => s.Id == request.StationId, ct);

        if (station is null)
            return (false, "Nie znaleziono wskazanej stacji.");

        var normalizedFuel = request.FuelType.ToUpperInvariant();
        var existingPrice = station.FuelPrices
            .FirstOrDefault(p => p.FuelType.Equals(normalizedFuel, StringComparison.OrdinalIgnoreCase));

        if (existingPrice is not null)
        {
            existingPrice.PricePerLiter = Math.Round(request.PricePerLiter.Value, 2);
            existingPrice.LastUpdated = DateTime.UtcNow;
            existingPrice.Source = "Raport użytkownika";
        }
        else
        {
            station.FuelPrices.Add(new FuelPriceEntity
            {
                FuelType = normalizedFuel,
                PricePerLiter = Math.Round(request.PricePerLiter.Value, 2),
                LastUpdated = DateTime.UtcNow,
                Source = "Raport użytkownika"
            });
        }

        await db.SaveChangesAsync(ct);
        return (true, null);
    }

    private static GasStationDto MapToDto(GasStationEntity entity, string? fuelTypeFilter = null)
    {
        var prices = entity.FuelPrices
            .Where(p => string.IsNullOrWhiteSpace(fuelTypeFilter) ||
                        p.FuelType.Equals(fuelTypeFilter, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.FuelType)
            .Select(p => new FuelPriceDto(p.FuelType, p.PricePerLiter, p.LastUpdated, p.Source))
            .ToList();

        var reviews = entity.Reviews
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Author, r.Rating, r.Comment, r.CreatedAt))
            .ToList();

        double? avgRating = entity.Reviews.Count > 0
            ? Math.Round(entity.Reviews.Average(r => r.Rating), 1)
            : null;

        return new GasStationDto(
            Id: entity.Id,
            Name: entity.Name,
            Address: entity.Address,
            Latitude: entity.Latitude,
            Longitude: entity.Longitude,
            AverageRating: avgRating,
            FuelPrices: prices,
            Reviews: reviews
        );
    }
}