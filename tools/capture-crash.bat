@echo off
setlocal
set OUTFILE=vaani-crash.txt
echo Clearing logcat buffer...
adb logcat -c
echo Streaming errors for com.amit020892.vaani (tap Vaani on your phone, then press Ctrl+C)...
adb logcat -v time *:E | findstr /i "vaani AndroidRuntime DOTNET mono-rt FATAL chromium" > "%OUTFILE%"
echo Saved crash log to %OUTFILE%
