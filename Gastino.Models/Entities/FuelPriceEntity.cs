namespace Gastino.Models.Entities;

public class FuelPriceEntity
{
    public int Id { get; set; }
    public string GasStationId { get; set; } = string.Empty;
    public GasStationEntity? GasStation { get; set; }

    public string FuelType { get; set; } = "PB95";
    public decimal PricePerLiter { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public string Source { get; set; } = "API";
}
