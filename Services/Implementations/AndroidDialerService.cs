namespace Vaani.Services;

public sealed class AndroidDialerService : IDialerService
{
    public async Task<bool> EnsurePermissionsAsync()
    {
        var micStatus = await Permissions.RequestAsync<Permissions.Microphone>();
        var contactsStatus = await Permissions.RequestAsync<Permissions.ContactsRead>();

#if ANDROID
        var callLogStatus = await Permissions.RequestAsync<CallLogPermission>();
        return micStatus == PermissionStatus.Granted &&
               contactsStatus == PermissionStatus.Granted &&
               callLogStatus == PermissionStatus.Granted;
#else
        return micStatus == PermissionStatus.Granted && contactsStatus == PermissionStatus.Granted;
#endif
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
    private sealed class CallLogPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { (Android.Manifest.Permission.ReadCallLog, true) };
    }

    private sealed class CallPhonePermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { (Android.Manifest.Permission.CallPhone, true) };
    }
#endif
}
