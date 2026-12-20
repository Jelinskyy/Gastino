let map;
let markers = [];
let dotNetRef;

window.gasMapInterop = {
    initMap: function (elementId, centerLat, centerLng, zoom, stations, dotNetHelper) {
        dotNetRef = dotNetHelper;

        const center = { lat: centerLat, lng: centerLng };
        map = new google.maps.Map(document.getElementById(elementId), {
            center: center,
            zoom: zoom,
            mapTypeControl: false,
            streetViewControl: false
        });

        this.updateMarkers(stations);
    },

    updateMarkers: function (stations) {
        if (!map) return;

        markers.forEach(m => m.setMap(null));
        markers = [];

        stations.forEach(station => {
            const marker = new google.maps.Marker({
                position: { lat: station.latitude, lng: station.longitude },
                map: map,
                title: station.name
            });

            marker.addListener("click", () => {
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync("OnStationSelectedFromMap", station.id);
                }
            });

            markers.push(marker);
        });
    },

    focusStation: function (lat, lng, zoom = 15) {
        if (!map) return;
        map.panTo({ lat: lat, lng: lng });
        map.setZoom(zoom);
    }
};