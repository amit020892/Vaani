#requires -Version 5.1
<#
.SYNOPSIS Check, restore, build, publish, or optionally deploy Vaani.
.DESCRIPTION Build/publish do not require ADB. Deploy requires adb.exe and an authorized device.
#>
[CmdletBinding()]
param(
 [ValidateSet('Check','Restore','Build','Publish','Deploy')][string]$Action='Check',
 [switch]$InstallWorkload,
 [string]$Configuration='Debug',
 [string]$DeviceSerial
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$project=Join-Path $root 'src\Vaani\Vaani.csproj'
$framework='net10.0-android'
$runtime='android-arm64'
function Info([string]$m){Write-Host "[Vaani] $m" -ForegroundColor Cyan}
function Warn([string]$m){Write-Host "[Vaani] $m" -ForegroundColor Yellow}
function DotNet([string[]]$a){Info ("dotnet "+($a -join ' ')); & dotnet @a; if($LASTEXITCODE -ne 0){throw "dotnet failed: $LASTEXITCODE"}}
if(-not(Test-Path $project)){throw "Project not found: $project"}
if(-not(Get-Command dotnet -ErrorAction SilentlyContinue)){throw '.NET SDK missing. Install .NET 10.'}
Set-Location $root
$v=(& dotnet --version 2>&1 | Out-String).Trim()
Info ".NET SDK: $v"
if($v -notmatch '^10\.'){Warn 'Active SDK is not .NET 10.'}
$w=(& dotnet workload list 2>&1 | Out-String)
$hasWorkload=$w -match '(?m)^\s*maui-android\s'
if(-not $hasWorkload -and $InstallWorkload){DotNet @('workload','install','maui-android');$hasWorkload=$true}
if($hasWorkload){Info 'MAUI Android workload installed'}else{Warn 'MAUI Android workload missing; use -InstallWorkload or dotnet workload install maui-android'}
if(Get-Command java -ErrorAction SilentlyContinue){Info ("Java: "+((& java -version 2>&1 | Select-Object -First 1)))}else{Warn 'JDK not found on PATH; install JDK 17.'}
$adb=(Get-Command adb -ErrorAction SilentlyContinue)
if($adb){Info "ADB: $($adb.Source)"}else{Warn 'ADB not found. Build/Publish work; Deploy will not.'}
if($Action -eq 'Check'){if(-not $hasWorkload){exit 2};Info 'Prerequisite check complete. ADB is optional.';exit 0}
if(-not $hasWorkload){throw 'Install MAUI Android workload before building.'}
switch($Action){
 'Restore'{DotNet @('restore',$project)}
 'Build'{
  DotNet @('restore',$project)
  DotNet @('build',$project,'-f',$framework,'-c',$Configuration,'--no-restore')
  Info 'Build complete; no ADB/device required.'
 }
 'Publish'{
  DotNet @('restore',$project,'--runtime',$runtime)
  DotNet @('publish',$project,'-f',$framework,'-c','Release','-r',$runtime,'--no-restore','-p:AndroidPackageFormat=apk')
  $apk=Get-ChildItem (Join-Path $root 'src\Vaani\bin\Release') -Filter '*.apk' -File -Recurse -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
  if(-not $apk){throw 'Publish finished but no APK was found.'}
  $h=Get-FileHash $apk.FullName -Algorithm SHA256
  Info "APK: $($apk.FullName)"
  Info "SHA-256: $($h.Hash)"
 }
 'Deploy'{
  if(-not $adb){throw 'Deploy requires adb.exe. Use Publish and transfer APK manually if ADB is unavailable.'}
  DotNet @('restore',$project)
  DotNet @('build',$project,'-f',$framework,'-c','Debug','--no-restore')
  $out=(& $adb.Source devices 2>&1 | Out-String)
  if($LASTEXITCODE -ne 0){throw 'Could not query ADB devices.'}
  $devices=@($out -split '\r?\n' | Where-Object {$_ -match '^\S+\s+device$'})
  if($DeviceSerial){$devices=@($devices | Where-Object {$_ -match ('^'+[regex]::Escape($DeviceSerial)+'\s+device$')})}
  if($devices.Count -eq 0){throw 'No authorized device. Enable USB debugging and authorize this computer.'}
  $serial=($devices[0] -split '\s+')[0]
  if(-not $DeviceSerial -and $devices.Count -gt 1){Warn "Multiple devices; using $serial. Specify -DeviceSerial to choose."}
  $apk=Get-ChildItem (Join-Path $root 'src\Vaani\bin\Debug') -Filter '*.apk' -File -Recurse -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
  if(-not $apk){throw 'Build finished but no Debug APK was found.'}
  & $adb.Source -s $serial install -r $apk.FullName
  if($LASTEXITCODE -ne 0){throw 'APK installation failed.'}
  & $adb.Source -s $serial shell monkey -p 'com.amit020892.vaani' -c android.intent.category.LAUNCHER 1
  if($LASTEXITCODE -ne 0){throw 'APK installed but automatic launch failed.'}
  Info "Installed and launched on $serial."
 }
}
