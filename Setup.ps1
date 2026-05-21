# Run once: Right-click -> Run with PowerShell
# Downloads Haar cascade and restores NuGet packages

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$cascadeDir = Join-Path $root "SmartAttendanceSystem\HaarCascade"
$cascadeFile = Join-Path $cascadeDir "haarcascade_frontalface_default.xml"
$url = "https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml"

New-Item -ItemType Directory -Force -Path $cascadeDir | Out-Null
Write-Host "Downloading Haar cascade..."
Invoke-WebRequest -Uri $url -OutFile $cascadeFile -UseBasicParsing
Write-Host "Done: $cascadeFile"

Write-Host "Restoring NuGet packages..."
dotnet restore (Join-Path $root "SmartAttendanceSystem.sln")
Write-Host "Setup complete. Open SmartAttendanceSystem.sln in Visual Studio."
