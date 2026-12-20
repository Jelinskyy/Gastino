namespace Gastino.Models;

public class PriceReportRequest
{
    public string StationId { get; set; } = string.Empty;
    public string FuelType { get; set; } = "PB95";
    public decimal? PricePerLiter { get; set; }
}
