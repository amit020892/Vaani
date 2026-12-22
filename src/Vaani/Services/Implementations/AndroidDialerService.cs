namespace Vaani.Services;

public sealed class AndroidDialerService : IDialerService
{
    // Voice requires microphone access only. Contacts permission is requested
    // by the contact-search service when a search is actually submitted.
    public async Task<bool> EnsurePermissionsAsync()
    {
        var micStatus = await Permissions.RequestAsync<Permissions.Microphone>();
        return micStatus == PermissionStatus.Granted;
    }

    public Task<bool> DialAsync(string phoneNumber, bool autoCall = false)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Task.FromResult(false);

        try
        {
            // Always open the system dialer. Never place a call directly.
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(phoneNumber);
                return Task.FromResult(true);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dialer launch failed: {ex.GetType().Name}");
        }

        return Task.FromResult(false);
    }
}
