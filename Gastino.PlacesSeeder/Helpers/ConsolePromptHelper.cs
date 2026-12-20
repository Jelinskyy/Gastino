using Gastino.Models.GooglePlaces;

namespace Gastino.PlacesSeeder.Helpers;

internal static class ConsolePromptHelper
{
    public static void PrintSummary(
        GooglePlacesOptions opts,
        string connectionString,
        IReadOnlyList<LatLng> centers)
    {
        var maskedKey = MaskApiKey(opts.ApiKey);
        var effectiveRadius = opts.SplitIntoGrid ? opts.GridCellRadiusMeters : opts.RadiusMeters;

        Console.WriteLine("==========================================");
        Console.WriteLine("KONFIGURACJA (appsettings.json / config)");
        Console.WriteLine("==========================================");
        Console.WriteLine($"  ApiKey                : {maskedKey}");
        Console.WriteLine($"  Latitude              : {opts.Latitude:F6}");
        Console.WriteLine($"  Longitude             : {opts.Longitude:F6}");
        Console.WriteLine($"  RadiusMeters          : {opts.RadiusMeters} m");
        Console.WriteLine($"  SplitIntoGrid         : {opts.SplitIntoGrid}");
        Console.WriteLine($"  GridCellRadiusMeters  : {opts.GridCellRadiusMeters} m");
        Console.WriteLine($"  MaxResultCount        : {opts.MaxResultCount}");
        Console.WriteLine($"  GetplaceDetails       : {opts.GetplaceDetails}");
        Console.WriteLine($"  Promień pojed. zapyt. : {effectiveRadius} m");
        Console.WriteLine($"  ConnectionString      : {MaskConnectionString(connectionString)}");

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine($"PUNKTY WYSZUKIWANIA (liczba: {centers.Count})");
        Console.WriteLine("==========================================");
        for (var i = 0; i < centers.Count; i++)
        {
            Console.WriteLine($"  [{i + 1,2}] Lat: {centers[i].Latitude:F6}, Lng: {centers[i].Longitude:F6} (r={effectiveRadius} m)");
        }
        Console.WriteLine("==========================================");
    }

    public static void PrintUploadedSummary(IReadOnlyList<GooglePlace> places)
    {
        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine($"Znaleziono łącznie nowych stacji: {places.Count}.");
        Console.WriteLine("==========================================");
        foreach (var place in places)
        {
            Console.WriteLine($"{place.DisplayName} - Lat: {place.Location?.Latitude:F6}, Lng: {place.Location?.Longitude:F6}");
        }
        Console.WriteLine("==========================================");
    }

    public static bool ConfirmContinuation(string message)
    {
        while (true)
        {
            Console.Write(message + " [t/n]: ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input is "t" or "tak" or "y" or "yes")
                return true;

            if (input is "n" or "nie" or "no")
                return false;

            Console.WriteLine("Wpisz 't' (tak) lub 'n' (nie).");
        }
    }

    private static string MaskApiKey(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            return "(brak)";

        return apiKey.Length <= 8
            ? new string('*', apiKey.Length)
            : $"{apiKey[..4]}...{apiKey[^4..]}";
    }

    private static string MaskConnectionString(string cs)
    {
        var idx = cs.IndexOf("Password=", StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return cs;

        var endIdx = cs.IndexOf(';', idx);
        return endIdx < 0
            ? cs[..(idx + 9)] + "***"
            : cs[..(idx + 9)] + "***" + cs[endIdx..];
    }
}