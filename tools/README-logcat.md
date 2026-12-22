# Vaani Android 15 Crash Log Capture

With USB debugging enabled on your phone, run the script for your terminal, launch **Vaani** (`com.amit020892.vaani`), wait for the crash, then press `Ctrl+C`:

- **PowerShell:** `./tools/capture-crash.ps1`
- **CMD:** `tools\capture-crash.bat`
- **Bash / Git Bash / macOS / Linux:** `bash tools/capture-crash.sh`

All output is saved to `vaani-crash.txt` in your current working directory. Share the top 20–40 lines starting at `FATAL EXCEPTION` or `Unhandled exception`.
