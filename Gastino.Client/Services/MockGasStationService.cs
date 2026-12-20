using Gastino.Models;

namespace Gastino.Client.Services;

public class MockGasStationService : IGasStationService
{
    private readonly List<GasStationDto> _stations =
    [
        new(
            Id: "st-1",
            Name: "Stacja Centrum PB",
            Address: "ul. Grunwaldzka 102, Gdańsk",
            Latitude: 54.3809,
            Longitude: 18.6032,
            AverageRating: 4.5,
            FuelPrices:
            [
                new("PB95", 6.19m, DateTime.Now.AddHours(-2), "API"),
                new("ON", 6.29m, DateTime.Now.AddHours(-3), "API"),
                new("LPG", 2.89m, DateTime.Now.AddMinutes(-45), "Raport użytkownika")
            ],
            Reviews:
            [
                new("Marek K.", 5.0, "Szybka obsługa, aktualne ceny.", DateTime.Now.AddDays(-3)),
                new("Anna W.", 4.0, "Wygodny dojazd.", DateTime.Now.AddDays(-10))
            ]
        ),
        new(
            Id: "st-2",
            Name: "EcoFuel Wrzeszcz",
            Address: "al. Hallera 145, Gdańsk",
            Latitude: 54.3951,
            Longitude: 18.6294,
            AverageRating: 4.2,
            FuelPrices:
            [
                new("PB95", 6.14m, DateTime.Now.AddHours(-1), "API"),
                new("ON", 6.24m, DateTime.Now.AddHours(-1), "API")
            ],
            Reviews:
            [
                new("Piotr Z.", 4.2, "Dobre ceny paliw.", DateTime.Now.AddDays(-5))
            ]
        )
    ];

    public Task<List<GasStationDto>> GetStationsAsync()
        => Task.FromResult(_stations);

    public Task<GasStationDto?> GetStationByIdAsync(string id)
        => Task.FromResult(_stations.FirstOrDefault(s => s.Id == id));

    public Task<bool> ReportFuelPriceAsync(PriceReportRequest request)
    {
        if (request.PricePerLiter is null or <= 0 or > 25)
            return Task.FromResult(false);

        var station = _stations.FirstOrDefault(s => s.Id == request.StationId);
        if (station is null)
            return Task.FromResult(false);

        station.FuelPrices.RemoveAll(p =>
            p.FuelType.Equals(request.FuelType, StringComparison.OrdinalIgnoreCase));

        station.FuelPrices.Add(new FuelPriceDto(
            FuelType: request.FuelType,
            PricePerLiter: request.PricePerLiter.Value,
            LastUpdated: DateTime.Now,
            Source: "Raport użytkownika"
        ));

        return Task.FromResult(true);
    }

    public Task<bool> SubmitReviewAsync(ReviewRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Author) || request.Author.Length > 100 ||
            !double.IsFinite(request.Rating) || request.Rating is < 1 or > 5 ||
            string.IsNullOrWhiteSpace(request.Comment) || request.Comment.Length > 1000)
        {
            return Task.FromResult(false);
        }

        var stationIndex = _stations.FindIndex(s => s.Id == request.StationId);
        if (stationIndex < 0)
            return Task.FromResult(false);

        var station = _stations[stationIndex];
        var reviews = station.Reviews.ToList();
        reviews.Insert(0, new ReviewDto(
            Author: request.Author.Trim(),
            Rating: request.Rating,
            Comment: request.Comment.Trim(),
            CreatedAt: DateTime.UtcNow));

        _stations[stationIndex] = station with
        {
            Reviews = reviews,
            AverageRating = Math.Round(reviews.Average(review => review.Rating), 1)
        };

        return Task.FromResult(true);
    }
}