namespace assessment2526.Services;

public interface ILocationService
{
    Task<string> GetCurrentLocationAsync(CancellationToken cancellationToken = default);
}
