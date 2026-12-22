namespace Vaani.Services;

public interface IDialerService
{
    Task<bool> EnsurePermissionsAsync();
    Task<bool> DialAsync(string phoneNumber, bool autoCall = false);
}
