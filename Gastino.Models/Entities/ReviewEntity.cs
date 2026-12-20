namespace Gastino.Models.Entities;

public class ReviewEntity
{
    public int Id { get; set; }
    public string GasStationId { get; set; } = string.Empty;
    public GasStationEntity? GasStation { get; set; }

    public string Author { get; set; } = string.Empty;
    public double Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
