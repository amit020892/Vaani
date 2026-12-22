param(
    [string]$LogFile = "..\vaani-crash.txt",
    [string]$To = "sincereamitkumar@gamil.com"
)
if (-not (Test-Path $LogFile)) {
    Write-Error "Crash log not found at $LogFile. Run capture-crash.ps1 first."
    exit 1
}
$body = Get-Content -Raw -Path $LogFile
if ($body.Length -gt 4000) { $body = $body.Substring(0, 4000) }
$subject = [Uri]::EscapeDataString("Vaani Android Crash Log")
$encodedBody = [Uri]::EscapeDataString($body)
Start-Process "mailto:$To?subject=$subject&body=$encodedBody"
