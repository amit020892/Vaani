# Vaani source fixes

This archive is based on the uploaded `Vaani (2).zip` source snapshot.

## Startup and Blazor Hybrid

- Replaced the temporary native smoke-test screen with the actual MAUI `MainPage`.
- Added `MainPage.xaml` and its code-behind, hosting `BlazorWebView`.
- Added the root `Components/Routes.razor` router and connected it to `Home.razor`.
- Registered Blazor WebView services with `AddMauiBlazorWebView()`.

## Dependency injection

- Registered `ISpeechToText` using `SpeechToText.Default`.
- Registered the Vaani service interfaces and implementations used by the Razor components.
- Registered `ResilientSpeechService` and its dependencies.

## Android listening and calling

- Moved runtime permission checks before microphone foreground-service startup.
- Added the toolkit speech permission check before starting the microphone foreground service.
- Added runtime `CALL_PHONE` permission handling for direct-call mode.
- Avoided re-triggering the foreground-service stop action when the notification Stop action is used.
- Unsubscribed the notification callback when the Home component is disposed.

## WebView assets and build workflow

- Replaced the remote Bootstrap CDN dependency with local CSS so the app's first render does not depend on network access.
- Removed the hard-coded Android target SDK declaration from the manifest and left SDK targeting to the installed .NET MAUI workload.
- Corrected the Netlify workflow condition so it checks the job-level Netlify secret.

## Validation status

- XML files parsed successfully.
- Source-level startup and dependency-registration references were checked.
- A .NET Android build was **not run in this environment** because the .NET SDK / MAUI Android workload is not installed here. Run the build command in `README.md` before installing the resulting APK on a phone.
