# Vaani

A modular **.NET MAUI Blazor Hybrid** Android voice dialer that listens in **English (`en-IN`)** and **Hindi (`hi-IN`)**, parses spoken requests, searches your Android Contacts and recent call history, and dials instantly.

## Repository
- GitHub: `https://github.com/amit020892/Vaani`

## Project Structure
- `Models/` — `VoiceCommand.cs`, `ContactMatch.cs`
- `Services/` — `IVoiceCommandParser.cs`, `BilingualVoiceCommandParser.cs`, `INameNormalizer.cs`, `DevanagariTransliterator.cs`, `IContactSearchService.cs`, `AndroidContactSearchService.cs`, `IDialerService.cs`, `AndroidDialerService.cs`
- `Components/` — `LanguageToggle.razor`, `TranscriptCard.razor`, `MatchResultsList.razor`, `Pages/Home.razor`
- `Platforms/Android/AndroidManifest.xml` — Microphone, Contacts, Call Log, and Dialer permissions
- `.github/workflows/build-and-deploy.yml` — Automated APK build, signing, and Netlify download-page deployment

## GitHub Secrets Required
- `ANDROID_KEYSTORE_BASE64`
- `ANDROID_KEYSTORE_ALIAS`
- `ANDROID_KEYSTORE_PASS`
- `NETLIFY_AUTH_TOKEN`
- `NETLIFY_SITE_ID`
