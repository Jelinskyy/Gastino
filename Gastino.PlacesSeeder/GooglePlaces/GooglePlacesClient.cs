using System.Net.Http.Json;
using Gastino.Models.GooglePlaces;

namespace Gastino.PlacesSeeder.GooglePlaces;

public class GooglePlacesClient(HttpClient httpClient, string apiKey)
{
    private const string SearchNearbyUrl = "https://places.googleapis.com/v1/places:searchNearby";

    private const string NearbyFieldMask =
        "places.id,places.displayName,places.formattedAddress,places.location,places.rating";

    public async Task<List<GooglePlace>> SearchGasStationsAsync(
        double latitude,
        double longitude,
        double radiusMeters,
        int maxResultCount,
        string languageCode = "pl",
        CancellationToken ct = default)
    {
        var requestBody = new SearchNearbyRequest(
            IncludedTypes: ["gas_station"],
            MaxResultCount: Math.Clamp(maxResultCount, 1, 20),
            LanguageCode: languageCode,
            LocationRestriction: new LocationRestriction(
                new CircleRestriction(
                    new LatLng(latitude, longitude),
                    radiusMeters
                )
            )
        );

        using var request = new HttpRequestMessage(HttpMethod.Post, SearchNearbyUrl)
        {
            Content = JsonContent.Create(requestBody)
        };

        request.Headers.Add("X-Goog-Api-Key", apiKey);
        request.Headers.Add("X-Goog-FieldMask", NearbyFieldMask);

        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<SearchNearbyResponse>(cancellationToken: ct);
        return payload?.Places ?? [];
    }
}