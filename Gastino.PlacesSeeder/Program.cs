using Gastino.Models.GooglePlaces;
using Gastino.PlacesSeeder.GooglePlaces;
using Gastino.PlacesSeeder.Helpers;
using Gastino.Models.Data;
using Gastino.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

//Wczytywanie konfiguracji z pliku appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Brak ConnectionStrings:DefaultConnection.");

var options = configuration.GetSection("GooglePlaces").Get<GooglePlacesOptions>()
    ?? new GooglePlacesOptions();

if (string.IsNullOrWhiteSpace(options.ApiKey))
    throw new InvalidOperationException(
        "Brak sekretu GooglePlaces:ApiKey. Ustaw go poleceniem: dotnet user-secrets set \"GooglePlaces:ApiKey\" \"<klucz-api>\" --project Gastino.PlacesSeeder\\Gastino.PlacesSeeder.csproj");

// Generowanie punktów wyszukiwania
var centers = GridGenerator.GenerateSearchCenters(
    options.Latitude,
    options.Longitude,
    options.RadiusMeters,
    options.SplitIntoGrid,
    options.GridCellRadiusMeters);

// --- Ekran początkowy ---
ConsolePromptHelper.PrintSummary(options, connectionString, centers);

if (!ConsolePromptHelper.ConfirmContinuation("Czy kontynuować pobieranie danych z Google Places API?"))
{
    Console.WriteLine("Anulowano pobieranie danych. Wyjście z programu.");
    return;
}

// Ustanawianie połączenia z bazą danych
var dbOptions = new DbContextOptionsBuilder<GastinoDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new GastinoDbContext(dbOptions);
await db.Database.MigrateAsync();

// Pobieranie danych z Google Places API i redukcja duplikatów
using var httpClient = new HttpClient();
var placesClient = new GooglePlacesClient(httpClient, options.ApiKey);

var uniquePlaces = new Dictionary<string, GooglePlace>(StringComparer.Ordinal);
var searchRadius = options.SplitIntoGrid ? options.GridCellRadiusMeters : options.RadiusMeters;
var existingExternalIds = await db.GasStations
    .AsNoTracking()
    .Where(s => s.ExternalProviderId != null)
    .Select(s => s.ExternalProviderId!)
    .ToHashSetAsync();

foreach (var center in centers)
{
    var found = await placesClient.SearchGasStationsAsync(
        center.Latitude,
        center.Longitude,
        searchRadius,
        options.MaxResultCount);

    foreach (var place in found)
    {
        if (
            !string.IsNullOrWhiteSpace(place.Id) 
            && place.Location is not null
            && !existingExternalIds.Contains(place.Id))
        {
            uniquePlaces.TryAdd(place.Id, place);
        }
    }
}

// --- Pobrane wyniki ---
Console.Clear();
ConsolePromptHelper.PrintUploadedSummary(uniquePlaces.Values.ToList());

var seedReviews = ConsolePromptHelper.ConfirmContinuation(
    "Czy dodać do nowych stacji przykładowe recenzje (3-5 na stację)?");
var seedFuelPrices = ConsolePromptHelper.ConfirmContinuation(
    "Czy dodać do nowych stacji przykładowe ceny paliw (3-5 na stację)?");

if (!ConsolePromptHelper.ConfirmContinuation("Kontynuować zapis do bazy danych?"))
{
    Console.WriteLine("Anulowano zapis do bazy danych. Wyjście z programu.");
    return;
}

var addedStationsCount = 0;

foreach (var candidate in uniquePlaces.Values)
{
    var station = new GasStationEntity
    {
        Id = Guid.NewGuid().ToString("N"),
        Name = candidate.DisplayName?.Text,
        Address = candidate.FormattedAddress,
        Latitude = candidate.Location.Latitude,
        Longitude = candidate.Location.Longitude,
        ExternalProviderId = candidate.Id
    };

    if (seedReviews)
        station.Reviews.AddRange(SampleDataGenerator.CreateReviews());

    if (seedFuelPrices)
        station.FuelPrices.AddRange(SampleDataGenerator.CreateFuelPrices());

    db.GasStations.Add(station);
    existingExternalIds.Add(candidate.Id);
    addedStationsCount++;
}

await db.SaveChangesAsync();
Console.WriteLine(
    $"Zapis zakończony. Dodano nowych stacji: {addedStationsCount}.");