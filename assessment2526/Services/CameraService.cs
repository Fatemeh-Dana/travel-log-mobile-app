using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Media;

namespace assessment2526.Services;

public class CameraService : ICameraService
{
    public async Task<string> CapturePhotoAsync(bool useFrontCamera, CancellationToken cancellationToken = default)
    {
        if (!MediaPicker.Default.IsCaptureSupported)
            throw new InvalidOperationException("Camera capture is not available on this emulator/device.");

        var cameraPermission = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (cameraPermission != PermissionStatus.Granted)
            cameraPermission = await Permissions.RequestAsync<Permissions.Camera>();

        if (cameraPermission != PermissionStatus.Granted)
            throw new InvalidOperationException("Camera permission was not granted.");

        var options = new MediaPickerOptions
        {
            Title = $"travel_entry_{DateTime.UtcNow:yyyyMMdd_HHmmss}.jpg"
        };

        var photo = await MediaPicker.Default.CapturePhotoAsync(options);
        return await SaveToAppDataAsync(photo, cancellationToken);
    }

    public async Task<string> PickPhotoAsync(CancellationToken cancellationToken = default)
    {
        var permission = await Permissions.CheckStatusAsync<Permissions.Photos>();
        if (permission != PermissionStatus.Granted)
            permission = await Permissions.RequestAsync<Permissions.Photos>();

        if (permission != PermissionStatus.Granted)
            throw new InvalidOperationException("Photo library permission was not granted.");

        var photo = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
        {
            Title = "Select a travel photo"
        });

        return await SaveToAppDataAsync(photo, cancellationToken);
    }

    private static async Task<string> SaveToAppDataAsync(FileResult? photo, CancellationToken cancellationToken)
    {
        if (photo == null)
            throw new InvalidOperationException("No photo was selected.");

        var extension = Path.GetExtension(photo.FileName);
        if (string.IsNullOrWhiteSpace(extension))
            extension = ".jpg";

        var fileName = $"travel_entry_{DateTime.UtcNow:yyyyMMdd_HHmmssfff}{extension}";
        var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        await using var sourceStream = await photo.OpenReadAsync();
        await using var targetStream = File.OpenWrite(localPath);
        await sourceStream.CopyToAsync(targetStream, cancellationToken);

        return localPath;
    }
}
