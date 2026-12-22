namespace Vaani.Services;

public sealed class AndroidDialerService : IDialerService
{
    // Listening and contact search need only microphone and contacts access.
    // Call-log access is requested lazily by AndroidContactSearchService, and
    // CALL_PHONE is requested only when direct-call mode is selected.
    public async Task<bool> EnsurePermissionsAsync()
    {
        var micStatus = await Permissions.RequestAsync<Permissions.Microphone>();
        var contactsStatus = await Permissions.RequestAsync<Permissions.ContactsRead>();

        return micStatus == PermissionStatus.Granted &&
               contactsStatus == PermissionStatus.Granted;
    }

    public async Task<bool> DialAsync(string phoneNumber, bool autoCall = false)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        try
        {
#if ANDROID
            if (autoCall)
            {
                var permission = await Permissions.RequestAsync<CallPhonePermission>();
                if (permission != PermissionStatus.Granted)
                    return false;

                var callIntent = new Intent(Intent.ActionCall);
                callIntent.SetData(Android.Net.Uri.Parse($"tel:{phoneNumber}"));
                callIntent.AddFlags(ActivityFlags.NewTask);
                Platform.AppContext.StartActivity(callIntent);
                return true;
            }
#endif
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(phoneNumber);
                return true;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dial error: {ex}");
        }

        return false;
    }

#if ANDROID
    private sealed class CallPhonePermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { (Android.Manifest.Permission.CallPhone, true) };
    }
#endif
}
