using Gastino.Models.GooglePlaces;

namespace Gastino.PlacesSeeder.Helpers;

public static class GridGenerator
{
    private const double EarthRadiusMeters = 6_378_137.0;

    public static List<LatLng> GenerateSearchCenters(
        double centerLat,
        double centerLng,
        double totalRadiusMeters,
        bool splitIntoGrid,
        double cellRadiusMeters)
    {
        if (!splitIntoGrid || cellRadiusMeters <= 0 || cellRadiusMeters >= totalRadiusMeters)
        {
            return [new LatLng(centerLat, centerLng)];
        }

        // Lekkie zachodzenie na siebie komórek (1.4x promienia komórki)
        var stepMeters = cellRadiusMeters * 1.4;
        var rings = (int)Math.Ceiling(totalRadiusMeters / stepMeters);
        var points = new List<LatLng>();

        for (var dxIndex = -rings; dxIndex <= rings; dxIndex++)
        {
            for (var dyIndex = -rings; dyIndex <= rings; dyIndex++)
            {
                var dx = dxIndex * stepMeters;
                var dy = dyIndex * stepMeters;

                // Zachowujemy punkty mieszczące się w głównym obszarze kołowym
                if (Math.Sqrt(dx * dx + dy * dy) > totalRadiusMeters)
                    continue;

                var dLat = (dy / EarthRadiusMeters) * (180.0 / Math.PI);
                var cosLat = Math.Cos(centerLat * Math.PI / 180.0);
                var dLng = (dx / (EarthRadiusMeters * Math.Max(0.0001, cosLat))) * (180.0 / Math.PI);

                points.Add(new LatLng(centerLat + dLat, centerLng + dLng));
            }
        }

        return points.Count > 0 ? points : [new LatLng(centerLat, centerLng)];
    }
}