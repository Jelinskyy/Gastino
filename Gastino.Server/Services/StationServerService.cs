using Gastino.Models;
using Gastino.Models.Data;
using Gastino.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gastino.Server.Services;

public class StationServerService(GastinoDbContext db) : IStationServerService
{
    private static readonly HashSet<string> AllowedFuels =
        new(StringComparer.OrdinalIgnoreCase) { "PB95", "PB98", "ON", "ON+", "LPG" };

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

    public async Task<(bool Success, string? Error)> SubmitReviewAsync(
        ReviewRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.StationId))
            return (false, "Brak identyfikatora stacji.");

        if (string.IsNullOrWhiteSpace(request.Author) || request.Author.Length > 100)
            return (false, "Podaj autora recenzji (maksymalnie 100 znaków).");

        if (!double.IsFinite(request.Rating) || request.Rating is < 1 or > 5)
            return (false, "Ocena musi mieścić się w zakresie od 1 do 5.");

        if (string.IsNullOrWhiteSpace(request.Comment) || request.Comment.Length > 1000)
            return (false, "Treść recenzji jest wymagana i może mieć maksymalnie 1000 znaków.");

        var station = await db.GasStations
            .FirstOrDefaultAsync(s => s.Id == request.StationId, ct);

        if (station is null)
            return (false, "Nie znaleziono wskazanej stacji.");

        db.Reviews.Add(new ReviewEntity
        {
            GasStationId = station.Id,
            Author = request.Author.Trim(),
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        });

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