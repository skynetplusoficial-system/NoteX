# Prueba de arranque en Windows (la ejecuta GitHub Actions):
# abre NoteX en tema claro y oscuro, comprueba que sigue vivo y sin errores, y guarda capturas.
param([string]$Exe = "publish\NoteX.exe", [string]$OutDir = "screenshots")

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$dataDir = Join-Path $env:APPDATA "NoteX"
$errorLog = Join-Path $dataDir "errores.log"

function Save-Screenshot([string]$path) {
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
}

foreach ($theme in "Claro", "Oscuro") {
    New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
    Set-Content -Path (Join-Path $dataDir "ajustes.json") -Value "{ `"AlwaysOnTop`": true, `"Theme`": `"$theme`", `"TrayHintShown`": true }"

    $p = Start-Process -FilePath $Exe -PassThru
    Start-Sleep -Seconds 8
    if ($p.HasExited) { throw "NoteX se cerró al arrancar (tema $theme, código $($p.ExitCode))." }
    Save-Screenshot (Join-Path $OutDir "notex-$($theme.ToLower()).png")
    Stop-Process -Id $p.Id -Force
    Start-Sleep -Seconds 1
}

if (Test-Path $errorLog) {
    Get-Content $errorLog
    throw "NoteX registró errores al arrancar."
}
Write-Host "Prueba de arranque correcta."
