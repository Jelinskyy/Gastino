using Gastino.Models;
using Microsoft.JSInterop;

namespace Gastino.Client.Services;

public class GoogleMapsJsInterop : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;

    public GoogleMapsJsInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitMapAsync(
        string elementId,
        double lat,
        double lng,
        int zoom,
        IEnumerable<GasStationDto> stations,
        object dotNetHelper)
    {
        await _jsRuntime.InvokeVoidAsync(
            "gasMapInterop.initMap",
            elementId, lat, lng, zoom, stations, dotNetHelper);
    }

    public async Task UpdateMarkersAsync(IEnumerable<GasStationDto> stations)
    {
        await _jsRuntime.InvokeVoidAsync("gasMapInterop.updateMarkers", stations);
    }

    public async Task FocusStationAsync(double lat, double lng, int zoom = 15)
    {
        await _jsRuntime.InvokeVoidAsync("gasMapInterop.focusStation", lat, lng, zoom);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}