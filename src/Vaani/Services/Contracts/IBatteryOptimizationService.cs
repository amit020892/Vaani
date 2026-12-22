namespace Vaani.Services;

public interface IBatteryOptimizationService
{
    bool IsIgnoringBatteryOptimizations();
    void RequestIgnoreBatteryOptimizations();
    void OpenBatterySettings();
    string GetManufacturerGuidance();
}
