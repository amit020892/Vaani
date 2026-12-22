# Vaani

Vaani is a .NET MAUI Blazor Hybrid Android voice dialer. It is designed to recognize spoken requests in English (`en-IN`) and Hindi (`hi-IN`), search Android contacts and recent call history, and open the dialer or place a direct call when the user enables that option.

## Application startup

The Android application starts through this sequence:

1. `App` creates `MainPage`.
2. `MainPage.xaml` hosts the Blazor WebView.
3. The WebView loads `wwwroot/index.html`.
4. `Components/Routes.razor` routes the root URL to `Components/Pages/Home.razor`.
5. `MauiProgram` registers the speech toolkit and application services through dependency injection.

## Project structure

- `App.cs`, `MainPage.xaml`, `MainPage.xaml.cs` — native MAUI startup and Blazor WebView host.
- `Components/` — Blazor routes and UI components.
- `Models/` — voice command and contact match models.
- `Services/Contracts/` — service interfaces.
- `Services/Implementations/` — Android and application service implementations.
- `Platforms/Android/` — Android activity, manifest permissions, and foreground listening service.
- `wwwroot/` — local HTML and CSS assets. The startup UI does not depend on a remote CSS CDN.
- `.github/workflows/build-and-deploy.yml` — automated ARM64 Release APK build and optional Netlify deployment.

## Build the Android APK

Prerequisites:

- .NET 10 SDK
- MAUI Android workload
- JDK 17
- Android SDK components required by the installed .NET workload

From the repository root:

```bash
dotnet workload install maui-android
dotnet restore Vaani.csproj
dotnet publish Vaani.csproj -f net10.0-android -c Release -r android-arm64 -p:AndroidPackageFormat=apk
```

The CI workflow signs the APK using its cached CI keystore. Configure `NETLIFY_AUTH_TOKEN` and optionally `NETLIFY_SITE_ID` as GitHub Actions secrets to enable deployment to Netlify. The workflow also publishes a GitHub Release artifact.

## Android permissions

Vaani requests runtime access to the microphone, contacts, and call history. Direct calling additionally requests the Android `CALL_PHONE` permission when the user enables direct-call mode. Android notification and microphone foreground-service permissions are declared for the listening notification.

Grant only the permissions needed for the features you use. Android may restrict microphone foreground services when an app is not visible or when device-specific battery management is enabled.

## Troubleshooting a black screen or startup failure

1. Confirm the APK was built from the latest source commit.
2. Uninstall the previous Vaani build before installing a test APK if package/signing state changed.
3. Launch Vaani and wait for the Blazor WebView to initialize.
4. If startup still fails, capture Android logs using the scripts in `tools/` and share the first `FATAL EXCEPTION` or relevant `AndroidRuntime` error.

See [tools/README-logcat.md](tools/README-logcat.md) for log capture instructions.

## Repository

- GitHub: https://github.com/amit020892/Vaani
