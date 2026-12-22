param(
    [string]$SourcePng = "..\Resources\AppIcon\appicon.png",
    [string]$OutDir = "..\Platforms\Android\Resources"
)
$sizes = @{
    "mipmap-mdpi"    = 48
    "mipmap-hdpi"    = 72
    "mipmap-xhdpi"   = 96
    "mipmap-xxhdpi"  = 144
    "mipmap-xxxhdpi" = 192
}
Add-Type -AssemblyName System.Drawing
$src = [System.Drawing.Image]::FromFile((Resolve-Path $SourcePng))
foreach ($kv in $sizes.GetEnumerator()) {
    $dir = Join-Path $OutDir $kv.Key
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    $bmp = New-Bitmap $kv.Value $kv.Value
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.DrawImage($src, 0, 0, $kv.Value, $kv.Value)
    $bmp.Save((Join-Path $dir "appicon.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Save((Join-Path $dir "appicon_round.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $bmp.Dispose()
}
$src.Dispose()
Write-Host "Generated Android mipmap icons in $OutDir"
