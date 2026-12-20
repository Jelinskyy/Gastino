namespace Gastino.Models.Entities;

public class GasStationEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? ExternalProviderId { get; set; }

    public List<FuelPriceEntity> FuelPrices { get; set; } = [];
    public List<ReviewEntity> Reviews { get; set; } = [];
}
