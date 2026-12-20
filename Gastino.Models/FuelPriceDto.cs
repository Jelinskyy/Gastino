namespace Gastino.Models;

public record FuelPriceDto(
    string FuelType,
    decimal PricePerLiter,
    DateTime LastUpdated,
    string Source
);
