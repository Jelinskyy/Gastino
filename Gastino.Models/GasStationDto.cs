namespace Gastino.Models;

public record GasStationDto(
    string Id,
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    double? AverageRating,
    List<FuelPriceDto> FuelPrices,
    List<ReviewDto> Reviews
);
