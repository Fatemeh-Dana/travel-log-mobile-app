using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.Services;

public class LocationService : ILocationService
{
    private readonly ILogger<LocationService> _logger;

    public LocationService(ILogger<LocationService> logger)
    {
        _logger = logger;
    }

    public async Task<string> GetCurrentLocationAsync(CancellationToken cancellationToken = default)
    {
        var permission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (permission != PermissionStatus.Granted)
            permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (permission != PermissionStatus.Granted)
            throw new InvalidOperationException("Location permission was denied.");

        try
        {
            var location = await TryGetLocationAsync(cancellationToken);
            if (location == null)
                throw new InvalidOperationException("Could not get the location.");

            var placeName = await TryGetPlaceNameAsync(location);
            if (!string.IsNullOrWhiteSpace(placeName))
                return placeName;

            return $"{location.Latitude.ToString("F5", CultureInfo.InvariantCulture)}, {location.Longitude.ToString("F5", CultureInfo.InvariantCulture)}";
        }
        catch (FeatureNotSupportedException)
        {
            throw new InvalidOperationException("Location is not supported on this device.");
        }
        catch (FeatureNotEnabledException)
        {
            throw new InvalidOperationException("Please enable device location services and try again.");
        }
        catch (PermissionException)
        {
            throw new InvalidOperationException("Location permission is required.");
        }
    }

    private async Task<Location?> TryGetLocationAsync(CancellationToken cancellationToken)
    {
        var primaryRequest = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(15));
        var location = await Geolocation.Default.GetLocationAsync(primaryRequest, cancellationToken);
        if (location != null)
            return location;

        _logger.LogInformation("Primary geolocation request returned no result. Retrying with medium accuracy.");

        var fallbackRequest = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
        location = await Geolocation.Default.GetLocationAsync(fallbackRequest, cancellationToken);
        if (location != null)
            return location;

        _logger.LogInformation("Fallback geolocation request returned no result. Trying last known location.");

        return await Geolocation.Default.GetLastKnownLocationAsync();
    }

    private async Task<string?> TryGetPlaceNameAsync(Location location)
    {
        try
        {
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
            var place = placemarks?.FirstOrDefault();
            if (place == null)
                return null;

            var builder = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(place.Locality))
                builder.Append(place.Locality);
            else if (!string.IsNullOrWhiteSpace(place.SubAdminArea))
                builder.Append(place.SubAdminArea);

            if (!string.IsNullOrWhiteSpace(place.AdminArea))
            {
                if (builder.Length > 0)
                    builder.Append(", ");

                builder.Append(place.AdminArea);
            }

            if (!string.IsNullOrWhiteSpace(place.CountryName))
            {
                if (builder.Length > 0)
                    builder.Append(", ");

                builder.Append(place.CountryName);
            }

            return builder.Length > 0 ? builder.ToString() : null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Reverse geocoding failed for coordinates {Latitude}, {Longitude}.",
                location.Latitude,
                location.Longitude);

            return null;
        }
    }
}
