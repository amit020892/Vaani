# Vaani

**Find the right person and number without digging through Contacts.**

Vaani is an Android-first .NET MAUI Blazor Hybrid calling assistant. Type or speak in English or Hindi; Vaani searches device contacts and, when needed and permitted, recent call history; then it guides the user to the correct person and number.

[Product vision](docs/product/PRODUCT-VISION.md) · [Architecture](docs/architecture/SOLUTION-ARCHITECTURE.md) · [Search rules](docs/architecture/SEARCH-AND-MATCHING.md) · [Security](docs/security/PRIVACY-SECURITY.md) · [Local setup](docs/development/LOCAL-DEVELOPMENT.md) · [Roadmap](docs/roadmap/ROADMAP.md)

## Example requests
- “Call Rahul” / “राहुल को कॉल करो”
- “Call the number I used for Priya last time”
- “पापा को फोन लगाओ”
- “Show all numbers saved for Amit”

If multiple people share a name, Vaani asks which person. If one person has several numbers, Vaani shows a number chooser. **Search results never silently initiate a call.**

## Product principles
- Text is always available; speech is optional.
- Default to Android's dialer, with explicit user confirmation.
- Local-first: do not upload contacts or call history to a Vaani server.
- Request permissions just in time and explain why.
- No always-on microphone or background polling.
- Distinct no-match, permission-denied, provider-unavailable, and speech-error states.
- Accessible bilingual UI and battery-aware behavior.

## Current status
This repository contains an early MAUI Blazor Hybrid prototype with speech parsing, Android contact/call-log query code, dialer integration, and a basic UI. It is **not yet a complete or production-verified implementation**. Text-first search, stable person grouping, multi-number and duplicate-name selection, typed failure states, bilingual matching, safe dial confirmation, privacy UX, and automated tests remain delivery work. The current single-match flow can initiate dialing and must be changed to an explicit confirmation flow before general use. Call-log access and store-policy eligibility also require review.

## Repository layout
    .github/workflows/       Build, GitHub Release, Netlify
    docs/                    Product, architecture, security, quality, setup
    src/Vaani/               MAUI Blazor Hybrid application
    tools/android/           Local build/run and diagnostics

## Run locally (Windows PowerShell)
    Set-ExecutionPolicy -Scope Process Bypass
    .\tools\android\run-local.ps1 -Action Check
    .\tools\android\run-local.ps1 -Action Build
    .\tools\android\run-local.ps1 -Action Publish

Build and publish do not require ADB. Optional device deployment requires ADB:
    .\tools\android\run-local.ps1 -Action Deploy

## Manual build
    dotnet workload install maui-android
    dotnet restore .\src\Vaani\Vaani.csproj
    dotnet build .\src\Vaani\Vaani.csproj -f net10.0-android -c Debug
    dotnet publish .\src\Vaani\Vaani.csproj -f net10.0-android -c Release -r android-arm64 -p:AndroidPackageFormat=apk

## Documentation
| Document | Purpose |
|---|---|
| [Product vision](docs/product/PRODUCT-VISION.md) | User journey, examples, UX rules |
| [Architecture](docs/architecture/SOLUTION-ARCHITECTURE.md) | Reusable layers and service boundaries |
| [Search and matching](docs/architecture/SEARCH-AND-MATCHING.md) | Intent, Hindi/English normalization, ambiguity |
| [Security and privacy](docs/security/PRIVACY-SECURITY.md) | Permissions, data minimization, safe dialing |
| [Acceptance scenarios](docs/quality/SCENARIOS-AND-ACCEPTANCE.md) | Real-world edge cases |
| [Test strategy](docs/quality/TEST-STRATEGY.md) | Unit, Android, UI, release checks |
| [Local development](docs/development/LOCAL-DEVELOPMENT.md) | Windows setup and PowerShell helper |
| [Roadmap](docs/roadmap/ROADMAP.md) | Milestones and exit criteria |

Android Build runs on pushes to main. Release and Netlify workflows consume a selected successful build artifact. Netlify requires NETLIFY_AUTH_TOKEN and NETLIFY_SITE_ID. Never commit keystores, credentials, APKs, real contacts, call logs, or personal device dumps.

See [LICENSE](LICENSE).
