namespace assessment2526.Services;

public interface ICameraService
{
    Task<string> CapturePhotoAsync(bool useFrontCamera, CancellationToken cancellationToken = default);
    Task<string> PickPhotoAsync(CancellationToken cancellationToken = default);
}
