#if ANDROID
using Android.Content;
using Android.Net;
#endif
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;

namespace Vaani.Services;

public sealed class AndroidDialerService : IDialerService
{
    public async Task<bool> EnsurePermissionsAsync()
    {
        var micStatus = await Permissions.RequestAsync<Permissions.Microphone>();
        var contactsStatus = await Permissions.RequestAsync<Permissions.ContactsRead>();

#if ANDROID
        var callLogStatus = await Permissions.RequestAsync<CallLogPermission>();
        var phoneStatus = await Permissions.RequestAsync<Permissions.Phone>();
        return micStatus == PermissionStatus.Granted &&
               contactsStatus == PermissionStatus.Granted &&
               callLogStatus == PermissionStatus.Granted;
#else
        return micStatus == PermissionStatus.Granted && contactsStatus == PermissionStatus.Granted;
#endif
    }

    public Task<bool> DialAsync(string phoneNumber, bool autoCall = false)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Task.FromResult(false);

        try
        {
#if ANDROID
            if (autoCall)
            {
                var callIntent = new Intent(Intent.ActionCall);
                callIntent.SetData(Android.Net.Uri.Parse($"tel:{phoneNumber}"));
                callIntent.AddFlags(ActivityFlags.NewTask);
                Platform.AppContext.StartActivity(callIntent);
                return Task.FromResult(true);
            }
#endif
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(phoneNumber);
                return Task.FromResult(true);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Dial error: {ex.Message}");
        }

        return Task.FromResult(false);
    }

#if ANDROID
    private sealed class CallLogPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { (Android.Manifest.Permission.ReadCallLog, true) };
    }
#endif
}
