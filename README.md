# Vaani

Vaani is a .NET MAUI Blazor Hybrid Android voice dialer. It is designed to recognize spoken requests in English (`en-IN`) and Hindi (`hi-IN`), search Android contacts and recent call history, and open the dialer or place a direct call when the user enables that option.

## Repository structure

```text
.
├── .github/
│   └── workflows/             # Build, GitHub Release, and Netlify pipelines
├── docs/                      # Project and troubleshooting documentation
├── src/
│   └── Vaani/                 # MAUI Blazor Hybrid application
│       ├── Components/        # Blazor routes, pages, and UI components
│       ├── Models/            # Application models
│       ├── Platforms/Android/ # Android-specific entry point and manifest
│       ├── Resources/         # MAUI application resources and icons
│       ├── Services/
│       │   ├── Contracts/     # Service interfaces
│       │   └── Implementations/
│       ├── wwwroot/           # Local Blazor HTML and CSS assets
│       ├── App.cs
│       ├── MainPage.xaml
│       ├── MauiProgram.cs
│       └── Vaani.csproj
└── tools/
    └── android/               # Android diagnostic and icon helper scripts
```

## Application startup

1. `App` creates `MainPage`.
2. `MainPage.xaml` hosts the Blazor WebView.
3. The WebView loads `wwwroot/index.html`.
4. `Components/Routes.razor` routes the root URL to `Components/Pages/Home.razor`.
5. `MauiProgram` registers the speech toolkit and application services through dependency injection.

## Build the Android APK

Prerequisites:

- .NET 10 SDK
- MAUI Android workload
- JDK 17
- Android SDK components required by the installed .NET workload

From the repository root:

```bash
dotnet workload install maui-android
dotnet restore src/Vaani/Vaani.csproj
dotnet publish src/Vaani/Vaani.csproj -f net10.0-android -c Release -r android-arm64 -p:AndroidPackageFormat=apk
```

The GitHub Actions build workflow publishes an ARM64 APK as the `vaani-build-output` artifact. The release and Netlify workflows consume a selected successful build artifact and do not rebuild the application.

Configure `NETLIFY_AUTH_TOKEN` and `NETLIFY_SITE_ID` as repository secrets before running the Netlify deployment workflow.

## Android permissions

Vaani requests runtime access to the microphone, contacts, and call history. Direct calling additionally requests the Android `CALL_PHONE` permission when the user enables direct-call mode. Android notification and microphone foreground-service permissions are declared for the listening notification.

Grant only the permissions needed for the features you use. Android may restrict microphone foreground services when an app is not visible or when device-specific battery management is enabled.

## Troubleshooting

Android diagnostic scripts and instructions are in `tools/android/`. Additional project notes are in `docs/`.

## Theme

The app retains its existing navy, green, and light-background visual theme.
