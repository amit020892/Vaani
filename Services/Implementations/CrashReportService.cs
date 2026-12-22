using System.Text;

namespace Vaani.Services;

public sealed class CrashReportService : ICrashReportService
{
    private const string ReportsFolderName = "crash-reports";
    private const string PendingKey = "vaani_pending_crash_report";
    private static readonly object FileLock = new();

    public string RecipientEmail => "sincereamitkumar@gamil.com";

    public Task SaveCrashReportAsync(string source, Exception exception, CancellationToken cancellationToken = default)
    {
        try
        {
            var folder = GetReportsFolder();
            Directory.CreateDirectory(folder);

            var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
            var path = Path.Combine(folder, $"vaani-crash-{timestamp}.txt");

            var sb = new StringBuilder();
            sb.AppendLine("Vaani Crash / Exception Report");
            sb.AppendLine($"Recipient: {RecipientEmail}");
            sb.AppendLine($"UTC Time: {DateTimeOffset.UtcNow:O}");
            sb.AppendLine($"Source: {source}");
            sb.AppendLine($"AppVersion: {AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})");
#if ANDROID
            sb.AppendLine($"Device: {global::Android.OS.Build.Manufacturer} {global::Android.OS.Build.Model}");
            sb.AppendLine($"Android SDK: {(int)global::Android.OS.Build.VERSION.SdkInt} ({global::Android.OS.Build.VERSION.Release})");
#endif
            sb.AppendLine(new string('-', 60));
            sb.AppendLine(exception.ToString());

            lock (FileLock)
            {
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }

            Preferences.Default.Set(PendingKey, path);
        }
        catch
        {
            // Never throw from crash persistence.
        }

        return Task.CompletedTask;
    }

    public string? GetLatestCrashReportPath()
    {
        try
        {
            var pending = Preferences.Default.Get<string?>(PendingKey, null);
            if (!string.IsNullOrWhiteSpace(pending) && File.Exists(pending))
                return pending;

            var folder = GetReportsFolder();
            if (!Directory.Exists(folder))
                return null;

            return Directory.GetFiles(folder, "vaani-crash-*.txt")
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> EmailCrashReportAsync(string? reportPath = null)
    {
        var path = reportPath ?? GetLatestCrashReportPath();
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return false;

        try
        {
            string body = File.ReadAllText(path, Encoding.UTF8);
            if (body.Length > 6000)
                body = body[..6000] + "\n... [truncated; full report saved at " + path + "]";

            string subject = Uri.EscapeDataString($"Vaani Crash Report ({AppInfo.Current.VersionString})");
            string encodedBody = Uri.EscapeDataString(body);
            string mailtoUri = $"mailto:{RecipientEmail}?subject={subject}&body={encodedBody}";

#if ANDROID
            var context = Platform.AppContext;
            if (context is not null)
            {
                var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionSendto);
                intent.SetData(global::Android.Net.Uri.Parse($"mailto:{RecipientEmail}"));
                intent.PutExtra(global::Android.Content.Intent.ExtraEmail, new[] { RecipientEmail });
                intent.PutExtra(global::Android.Content.Intent.ExtraSubject, $"Vaani Crash Report ({AppInfo.Current.VersionString})");
                intent.PutExtra(global::Android.Content.Intent.ExtraText, body);
                intent.AddFlags(global::Android.Content.ActivityFlags.NewTask);
                context.StartActivity(intent);
                Preferences.Default.Remove(PendingKey);
                return true;
            }
#endif
            if (Launcher.Default.CanOpenAsync(mailtoUri).GetAwaiter().GetResult())
            {
                await Launcher.Default.OpenAsync(mailtoUri);
                Preferences.Default.Remove(PendingKey);
                return true;
            }
        }
        catch
        {
            // Fallback: keep report in PendingKey for next launch.
        }

        return false;
    }

    public async Task FlushPendingReportsAsync()
    {
        var latest = GetLatestCrashReportPath();
        if (string.IsNullOrWhiteSpace(latest))
            return;

        await EmailCrashReportAsync(latest);
    }

    private static string GetReportsFolder() =>
        Path.Combine(FileSystem.Current.AppDataDirectory, ReportsFolderName);
}
