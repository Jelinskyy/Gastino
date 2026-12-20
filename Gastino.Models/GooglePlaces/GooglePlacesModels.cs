using System.Text.Json.Serialization;

namespace Gastino.Models.GooglePlaces;

public class GooglePlacesOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public double Latitude { get; set; } = 54.35;
    public double Longitude { get; set; } = 18.64;
    public double RadiusMeters { get; set; } = 5000;
    public bool SplitIntoGrid { get; set; } = false;
    public double GridCellRadiusMeters { get; set; } = 1000;
    public int MaxResultCount { get; set; } = 20;
    public bool GetplaceDetails { get; set; } = false;
}

public record SearchNearbyRequest(
    [property: JsonPropertyName("includedTypes")] string[] IncludedTypes,
    [property: JsonPropertyName("maxResultCount")] int MaxResultCount,
    [property: JsonPropertyName("languageCode")] string LanguageCode,
    [property: JsonPropertyName("locationRestriction")] LocationRestriction LocationRestriction
);

public record LocationRestriction(
    [property: JsonPropertyName("circle")] CircleRestriction Circle
);

public record CircleRestriction(
    [property: JsonPropertyName("center")] LatLng Center,
    [property: JsonPropertyName("radius")] double Radius
);

public record LatLng(
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude
);

public record SearchNearbyResponse(
    [property: JsonPropertyName("places")] List<GooglePlace>? Places
);

public record GooglePlace(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("displayName")] LocalizedText? DisplayName,
    [property: JsonPropertyName("formattedAddress")] string? FormattedAddress,
    [property: JsonPropertyName("location")] LatLng? Location,
    [property: JsonPropertyName("rating")] double? Rating
);

public record LocalizedText(
    [property: JsonPropertyName("text")] string? Text
);
