let map;
let markers = [];
let dotNetRef;
let selectedInfoWindow;
let hoverInfoWindow;
let hoverCloseTimer;
let selectedStationId = null;
let mapClickIgnoreUntil = 0;
let normalMarkerIcon;
let selectedMarkerIcon;
let otherMarkersHidden = false;
let otherMarkersButton;

let resolveGoogleMapsReady;
let rejectGoogleMapsReady;
const googleMapsReady = new Promise((resolve, reject) => {
    resolveGoogleMapsReady = resolve;
    rejectGoogleMapsReady = reject;
});

function escapeHtml(value) {
    const element = document.createElement("div");
    element.textContent = value == null ? "" : String(value);
    return element.innerHTML;
}

function formatPrice(price) {
    if (price == null) return null;
    const numericPrice = Number(price);
    if (!Number.isFinite(numericPrice)) return null;
    return numericPrice.toFixed(2).replace(".", ",") + " zł";
}

function buildStationInfoWindow(station) {
    const name = escapeHtml(station.name);
    const address = escapeHtml(station.address);
    const rating = station.averageRating == null
        ? null
        : Number(station.averageRating);

    const ratingHtml = Number.isFinite(rating)
        ? `<div class="station-info-rating"><span aria-hidden="true">★</span> ${rating.toFixed(1)}</div>`
        : `<div class="station-info-rating station-info-no-rating">Brak ocen</div>`;

    const prices = Array.isArray(station.fuelPrices)
        ? station.fuelPrices
            .map(fuel => {
                const price = formatPrice(fuel.pricePerLiter);
                return price
                    ? `<div class="station-info-fuel"><span>${escapeHtml(fuel.fuelType)}</span><strong>${price}</strong></div>`
                    : null;
            })
            .filter(Boolean)
            .join("")
        : "";

    const pricesHtml = prices
        ? `<div class="station-info-prices">${prices}</div>`
        : `<div class="station-info-empty">Brak aktualnych cen</div>`;

    return `
        <div class="station-info-window">
            <div class="station-info-header">
                <div>
                    <div class="station-info-name">${name}</div>
                    ${address ? `<div class="station-info-address">${address}</div>` : ""}
                </div>
                ${ratingHtml}
            </div>
            ${pricesHtml}
        </div>`;
}

function closeHoverInfoWindowLater() {
    window.clearTimeout(hoverCloseTimer);
    hoverCloseTimer = window.setTimeout(() => {
        if (hoverInfoWindow) hoverInfoWindow.close();
    }, 120);
}

function openSelectedStation(station, marker) {
    mapClickIgnoreUntil = Date.now() + 300;
    window.clearTimeout(hoverCloseTimer);
    if (hoverInfoWindow) hoverInfoWindow.close();

    markers.forEach(item => item.setIcon(normalMarkerIcon));
    marker.setIcon(selectedMarkerIcon);
    marker.setZIndex(google.maps.Marker.MAX_ZINDEX);
    selectedStationId = station.id;
    selectedInfoWindow.setContent(buildStationInfoWindow(station));
    selectedInfoWindow.open({ map, anchor: marker });
}

function clearSelectedStation() {
    selectedStationId = null;
    markers.forEach(item => {
        item.setIcon(normalMarkerIcon);
        item.setZIndex(null);
    });
    if (selectedInfoWindow) selectedInfoWindow.close();
    if (hoverInfoWindow) hoverInfoWindow.close();

    if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnStationSelectionCleared");
    }
}

window.gasMapInterop = {
    onGoogleMapsLoaded: function () {
        resolveGoogleMapsReady();
    },

    onGoogleMapsLoadError: function () {
        rejectGoogleMapsReady(new Error("Google Maps JavaScript API failed to load."));
    },

    initMap: async function (elementId, centerLat, centerLng, zoom, stations, dotNetHelper, initialStationId) {
        await googleMapsReady;
        dotNetRef = dotNetHelper;

        const createPinIcon = (color, selected) => {
            const width = selected ? 36 : 28;
            const height = selected ? 48 : 36;
            const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" viewBox="0 0 48 64"><path d="M24 1C11.3 1 1 11.3 1 24c0 17 23 39 23 39s23-22 23-39C47 11.3 36.7 1 24 1z" fill="${color}" stroke="#fff" stroke-width="2"/><path d="M17 35V18h11v17M15 35h15M19 22h7M28 21h3l3 3v8c0 2-3 2-3 0v-5h-3" fill="none" stroke="#fff" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"/></svg>`;

            return {
                url: `data:image/svg+xml;charset=UTF-8,${encodeURIComponent(svg)}`,
                scaledSize: new google.maps.Size(width, height),
                anchor: new google.maps.Point(width / 2, height - 1)
            };
        };

        normalMarkerIcon = createPinIcon("#299764", false);
        selectedMarkerIcon = createPinIcon("#198754", true);

        const center = { lat: centerLat, lng: centerLng };
        map = new google.maps.Map(document.getElementById(elementId), {
            center: center,
            zoom: zoom,
            mapTypeControl: false,
            streetViewControl: false
        });
        this.addOtherMarkersControl();

        selectedInfoWindow = new google.maps.InfoWindow({
            disableAutoPan: false,
            headerDisabled: true
        });
        hoverInfoWindow = new google.maps.InfoWindow({
            disableAutoPan: false,
            headerDisabled: true
        });
        selectedStationId = initialStationId || null;

        map.addListener("click", () => {
            if (Date.now() >= mapClickIgnoreUntil) clearSelectedStation();
        });
        this.updateMarkers(stations);
    },

    addOtherMarkersControl: function () {
        const control = document.createElement("div");
        otherMarkersButton = document.createElement("button");
        otherMarkersButton.type = "button";
        otherMarkersButton.textContent = "Ukryj inne punkty";
        otherMarkersButton.setAttribute("aria-pressed", "false");
        otherMarkersButton.title = "Ukryj punkty i miejsca Google Maps";
        Object.assign(otherMarkersButton.style, {
            backgroundColor: "#198754",
            border: "0",
            borderRadius: "3px",
            boxShadow: "0 1px 4px rgba(0,0,0,.3)",
            color: "#fefef8",
            cursor: "pointer",
            fontFamily: "Roboto, Arial, sans-serif",
            fontSize: "14px",
            fontWeight: "500",
            lineHeight: "38px",
            margin: "10px",
            padding: "0 12px"
        });

        otherMarkersButton.addEventListener("click", () => {
            otherMarkersHidden = !otherMarkersHidden;
            map.setOptions({
                styles: otherMarkersHidden
                    ? [{ featureType: "poi", elementType: "all", stylers: [{ visibility: "off" }] }]
                    : null
            });
            otherMarkersButton.textContent = otherMarkersHidden
                ? "Pokaż inne punkty"
                : "Ukryj inne punkty";
            otherMarkersButton.setAttribute("aria-pressed", String(otherMarkersHidden));
            otherMarkersButton.title = otherMarkersHidden
                ? "Pokaż punkty i miejsca Google Maps"
                : "Ukryj punkty i miejsca Google Maps";
        });

        control.appendChild(otherMarkersButton);
        map.controls[google.maps.ControlPosition.TOP_LEFT].push(control);
    },

    updateMarkers: function (stations) {
        if (!map) return;

        markers.forEach(m => m.setMap(null));
        markers = [];

        stations.forEach(station => {
            const marker = new google.maps.Marker({
                position: { lat: station.latitude, lng: station.longitude },
                map: map,
                title: station.name,
                icon: selectedStationId === station.id ? selectedMarkerIcon : normalMarkerIcon
            });
            marker.station = station;

            marker.addListener("mouseover", () => {
                window.clearTimeout(hoverCloseTimer);

                if (selectedStationId !== station.id) {
                    hoverInfoWindow.setContent(buildStationInfoWindow(station));
                    hoverInfoWindow.open({ map, anchor: marker });
                } else if (hoverInfoWindow) {
                    hoverInfoWindow.close();
                }
            });

            marker.addListener("mouseout", () => {
                if (selectedStationId !== station.id) closeHoverInfoWindowLater();
            });

            marker.addListener("click", () => {
                openSelectedStation(station, marker);
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync("OnStationSelectedFromMap", station.id);
                }
            });

            markers.push(marker);

            if (selectedStationId === station.id) {
                window.setTimeout(() => openSelectedStation(station, marker), 0);
            }
        });
    },

    focusStation: function (lat, lng, zoom = 15, stationId = null) {
        if (!map) return;
        map.panTo({ lat: lat, lng: lng });
        map.setZoom(zoom);

        if (stationId) {
            selectedStationId = stationId;
            const marker = markers.find(item => {
                const position = item.getPosition();
                return position && position.lat() === lat && position.lng() === lng;
            });

            if (marker) {
                const station = marker.station;
                if (station) openSelectedStation(station, marker);
            }
        }
    }
};