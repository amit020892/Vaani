# Capture Vaani (com.amit020892.vaani) startup crashes on Android 15
$package = "com.amit020892.vaani"
$outFile = "vaani-crash.txt"

Write-Host "Clearing logcat buffer..."
adb logcat -c

Write-Host "Streaming errors for $package (tap Vaani on your phone, then press Ctrl+C)..."
adb logcat -v time *:E |
    Select-String -Pattern "com\.amit020892\.vaani|AndroidRuntime|DOTNET|mono-rt|FATAL|chromium" |
    Tee-Object -FilePath $outFile
