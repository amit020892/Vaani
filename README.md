# Vaani

**Find the right person and number without digging through Contacts.**

Vaani is an Android-first .NET MAUI Blazor Hybrid calling assistant. Search device contacts by typing in English or Hindi, choose the correct person and number, then review it in the Android system dialer. Push-to-talk voice input is available as an optional way to enter a request.

[Product vision](docs/product/PRODUCT-VISION.md) · [Architecture](docs/architecture/SOLUTION-ARCHITECTURE.md) · [Search rules](docs/architecture/SEARCH-AND-MATCHING.md) · [Security](docs/security/PRIVACY-SECURITY.md) · [Local setup](docs/development/LOCAL-DEVELOPMENT.md) · [Roadmap](docs/roadmap/ROADMAP.md)

## Example requests
- “Rahul” / “राहुल”
- “Call Rahul” / “राहुल को कॉल करो”
- “पापा”
- “Amit Kumar”

People are grouped by Android contact ID, not display name. Two different people with the same name remain separate choices. Multiple numbers belonging to one contact are shown under that person. **Search never places a call or opens the dialer automatically.** The user selects a number and explicitly chooses “Open dialer”.

## Product principles
- Text search works without microphone permission.
- Default to Android's system dialer; the user completes the call.
- Local-first: contacts are read on-device and are not uploaded to a Vaani server.
- Request permissions just in time and explain why.
- No always-on microphone or background polling.
- Distinct no-match, permission-denied, provider-unavailable, and failure states.
- Keep the navy/green/light theme.

## Current implementation status
Milestone 1 implementation is in progress on branch `feature/milestone-1-text-contact-search`. It adds a text composer, on-device contact lookup, grouping by stable Android contact ID, multiple-number selection, duplicate-name separation, and an explicit confirmation before opening the system dialer. Voice recognition only supplies an editable transcript; it does not initiate a search or call automatically.

This is an initial implementation and has **not yet been build-verified or device-tested**. Android provider compatibility, permission behavior, Hindi/English matching quality, accessibility, and automated regression tests remain to be validated. Recent call history is not part of this milestone; its permission and Google Play policy eligibility require a separate review.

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
