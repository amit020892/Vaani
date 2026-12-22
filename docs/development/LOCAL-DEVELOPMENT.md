# Local Development — Windows

## Prerequisites
Windows 10/11, .NET 10 SDK, MAUI Android workload, JDK 17, Android SDK/platform tools for device deployment, and optionally Visual Studio 2022 with MAUI workload.

Check dotnet --info, dotnet workload list, and java -version.

## Clone
    git clone https://github.com/amit020892/Vaani.git
    Set-Location .\Vaani

Open src\Vaani\Vaani.csproj in Visual Studio or use the PowerShell helper.

## PowerShell helper
    Set-ExecutionPolicy -Scope Process Bypass
    .\tools\android\run-local.ps1 -Action Check
    .\tools\android\run-local.ps1 -Action Restore
    .\tools\android\run-local.ps1 -Action Build
    .\tools\android\run-local.ps1 -Action Publish

Actions: Check inspects .NET/workload/Java/optional ADB; Restore restores packages; Build compiles Debug; Publish creates Release ARM64 APK and prints SHA-256; Deploy builds, installs, and launches on an authorized connected device (ADB required).

Install the workload with:
    .\tools\android\run-local.ps1 -Action Check -InstallWorkload

The script does not install Android SDK or ADB.

## Manual commands
    dotnet workload install maui-android
    dotnet restore .\src\Vaani\Vaani.csproj
    dotnet build .\src\Vaani\Vaani.csproj -f net10.0-android -c Debug
    dotnet publish .\src\Vaani\Vaani.csproj -f net10.0-android -c Release -r android-arm64 -p:AndroidPackageFormat=apk

Publish output is under src\Vaani\bin\Release\; exact subfolder varies by SDK.

## Deploy and troubleshoot
Deploy requires USB debugging, an authorized device, adb.exe on PATH, and Android SDK components. Without ADB, publish and transfer the APK manually; ADB is not required on the phone.

Confirm project path, MAUI workload, and JDK 17. For a blank WebView, verify wwwroot/index.html is packaged as wwwroot/index.html and Blazor WebView is restored. ADB-based diagnostics require ADB. Never share unredacted personal logs.

Do not commit bin, obj, .vs, keystores, passwords, APKs, or device logs.
