namespace Vaani.Services;

public interface ICrashReportService
{
    string RecipientEmail { get; }
    Task SaveCrashReportAsync(string source, Exception exception, CancellationToken cancellationToken = default);
    string? GetLatestCrashReportPath();
    Task<bool> EmailCrashReportAsync(string? reportPath = null);
    Task FlushPendingReportsAsync();
}
