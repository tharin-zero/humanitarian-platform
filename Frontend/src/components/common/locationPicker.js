import { integrationsApi } from "../../api/integrations.api.js";
import { icon } from "./icon.js";

let activeInstance = null;

export function renderLocationPicker() {
  return `<div class="location-picker" id="location-picker">
    <button class="button button--primary" type="button" id="location-locate-button">${icon("crosshair", "icon--sm")}<span>Use my current location</span></button>
    <div class="location-search">
      <label class="sr-only" for="location-search-input">Search for an address</label>
      <input id="location-search-input" type="search" placeholder="Search by address or area" autocomplete="off">
      <button class="button button--secondary" type="button" id="location-search-button">${icon("search", "icon--sm")}<span>Search</span></button>
    </div>
    <div id="location-map" class="location-picker__map" role="application" aria-label="Choose the assistance location on the map"></div>
    <p id="location-status" class="location-status" role="status">Tap the map to place a pin, search for an address, or use your current location.</p>
    <button class="button button--ghost button--sm location-clear" type="button" id="location-clear-button" disabled>${icon("trash", "icon--sm")}<span>Clear</span></button>
    <details class="coords-details">
      <summary>Enter coordinates manually</summary>
      <div class="coords">
        <label class="form-field coordinate-field" for="location-latitude">
          <span>Latitude</span>
          <input id="location-latitude" name="latitude" type="text" inputmode="decimal" required value="" aria-describedby="location-latitude-error">
          <span class="form-field__error" id="location-latitude-error" aria-live="polite"></span>
        </label>
        <label class="form-field coordinate-field" for="location-longitude">
          <span>Longitude</span>
          <input id="location-longitude" name="longitude" type="text" inputmode="decimal" required value="" aria-describedby="location-longitude-error">
          <span class="form-field__error" id="location-longitude-error" aria-live="polite"></span>
        </label>
      </div>
    </details>
  </div>`;
}

export async function initLocationPicker() {
  if (typeof document === "undefined") return null;
  activeInstance?.destroy();

  const leafletModule = await import("leaflet");
  await import("leaflet/dist/leaflet.css");
  const root = document.querySelector("#location-picker");
  if (!root) return null;

  const L = leafletModule.default || leafletModule;
  const mapElement = root.querySelector("#location-map");
  const latitudeInput = root.querySelector("#location-latitude");
  const longitudeInput = root.querySelector("#location-longitude");
  const status = root.querySelector("#location-status");
  const searchInput = root.querySelector("#location-search-input");
  const searchButton = root.querySelector("#location-search-button");
  const locateButton = root.querySelector("#location-locate-button");
  const clearButton = root.querySelector("#location-clear-button");
  const controller = new AbortController();
  let destroyed = false;
  let marker = null;

  const markerIcon = L.divIcon({
    className: "location-marker",
    html: '<span class="location-marker__dot"></span>',
    iconSize: [34, 42],
    iconAnchor: [17, 42]
  });

  const map = L.map(mapElement, { center: [20, 0], zoom: 2, minZoom: 2, maxZoom: 19 });
  L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 19,
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
  }).addTo(map);

  function setStatus(message, isError = false) {
    status.textContent = message;
    status.classList.toggle("is-error", isError);
  }

  function setPin(latitude, longitude, { fly = false, message } = {}) {
    const lat = Number(latitude);
    const lng = Number(longitude);
    if (!Number.isFinite(lat) || !Number.isFinite(lng) || Math.abs(lat) > 90 || Math.abs(lng) > 180) return false;
    if (destroyed) return false;

    const formattedLat = lat.toFixed(6);
    const formattedLng = lng.toFixed(6);
    latitudeInput.value = formattedLat;
    longitudeInput.value = formattedLng;
    clearButton.disabled = false;

    if (marker) marker.setLatLng([lat, lng]);
    else marker = L.marker([lat, lng], { draggable: true, icon: markerIcon }).addTo(map);

    if (fly) map.flyTo([lat, lng], Math.max(map.getZoom(), 14), { duration: 0.8 });
    setStatus(message || `Pin placed at ${formattedLat}, ${formattedLng}. Drag the pin to adjust it.`);
    return true;
  }

  function clearPin() {
    marker?.remove();
    marker = null;
    latitudeInput.value = "";
    longitudeInput.value = "";
    clearButton.disabled = true;
    setStatus("Pin cleared. Click the map to choose a new location.");
  }

  map.on("click", (event) => setPin(event.latlng.lat, event.latlng.lng));

  marker = null;
  map.on("load", () => {
    if (!destroyed) map.invalidateSize();
  });

  const onResize = () => {
    if (!destroyed) map.invalidateSize();
  };
  window.addEventListener("resize", onResize, { signal: controller.signal });
  document.addEventListener("visibilitychange", onResize, { signal: controller.signal });

  async function searchAddress() {
    const address = searchInput.value.trim();
    if (!address) {
      setStatus("Enter an address to search.", true);
      searchInput.focus();
      return;
    }
    searchButton.disabled = true;
    setStatus("Searching for that address…");
    try {
      const result = await integrationsApi.geocode(address);
      const latitude = Number(result?.latitude);
      const longitude = Number(result?.longitude);
      if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) throw new Error("No matching location was found.");
      setPin(latitude, longitude, { fly: true, message: `Found ${result.displayName || address}. Drag the pin if the exact spot is different.` });
    } catch (error) {
      setStatus(error.message || "Address search failed. You can still click the map to place a pin.", true);
    } finally {
      searchButton.disabled = false;
    }
  }

  async function useCurrentLocation() {
    if (!navigator.geolocation) {
      setStatus("Your browser does not support location detection. Search for an address or click the map instead.", true);
      return;
    }
    locateButton.disabled = true;
    setStatus("Getting your current location…");
    navigator.geolocation.getCurrentPosition(
      (position) => {
        if (destroyed) return;
        setPin(position.coords.latitude, position.coords.longitude, { fly: true, message: "Current location selected. Drag the pin if you need to adjust it." });
        locateButton.disabled = false;
      },
      (error) => {
        if (destroyed) return;
        const message = error.code === 1
          ? "Location permission was denied. Search for an address or click the map instead."
          : "Your current location could not be determined. Search for an address or click the map instead.";
        setStatus(message, true);
        locateButton.disabled = false;
      },
      { enableHighAccuracy: true, timeout: 10000, maximumAge: 60000 }
    );
  }

  searchButton.addEventListener("click", searchAddress, { signal: controller.signal });
  searchInput.addEventListener("keydown", (event) => {
    if (event.key === "Enter") {
      event.preventDefault();
      searchAddress();
    }
  }, { signal: controller.signal });
  locateButton.addEventListener("click", useCurrentLocation, { signal: controller.signal });
  clearButton.addEventListener("click", clearPin, { signal: controller.signal });

  if (latitudeInput.value && longitudeInput.value) setPin(latitudeInput.value, longitudeInput.value);

  activeInstance = {
    destroy() {
      if (destroyed) return;
      destroyed = true;
      controller.abort();
      map.remove();
      if (activeInstance === this) activeInstance = null;
    }
  };
  return activeInstance;
}
