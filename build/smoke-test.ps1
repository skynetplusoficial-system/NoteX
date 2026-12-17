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

    if ($theme -eq "Claro") {
        # Buscador: escribir sin tilde y copiar con Enter la primera coincidencia.
        Set-Clipboard -Value "vacio"
        $shell = New-Object -ComObject WScript.Shell
        $null = $shell.AppActivate($p.Id)
        Start-Sleep -Milliseconds 500
        $shell.SendKeys("devolucion")
        Start-Sleep -Seconds 1
        Save-Screenshot (Join-Path $OutDir "notex-busqueda.png")
        $shell.SendKeys("{ENTER}")
        Start-Sleep -Seconds 1
        $clip = Get-Clipboard -Raw
        if ($clip -match "Solicitamos la devoluci") { Write-Host "Buscador + Enter: copiado correctamente." }
        else { Write-Host "::warning::El buscador no copió lo esperado (puede ser el foco en el servidor de pruebas). Portapapeles: $clip" }
        if ($p.HasExited) { throw "NoteX se cerró al usar el buscador." }
    }
    Stop-Process -Id $p.Id -Force
    Start-Sleep -Seconds 1
}

if (Test-Path $errorLog) {
    Get-Content $errorLog
    throw "NoteX registró errores al arrancar."
}
Write-Host "Prueba de arranque correcta."
