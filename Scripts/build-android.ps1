param(
  [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2022.3.50f1\Editor\Unity.exe",
  [string]$OutputPath = "Builds/Android/EcoWasteAR.apk"
)

$projectPath = Split-Path -Parent $PSScriptRoot
$logFile = Join-Path $projectPath "Builds/android-build.log"

New-Item -ItemType Directory -Force -Path (Split-Path $OutputPath) | Out-Null

& $UnityPath `
  -batchmode `
  -nographics `
  -quit `
  -projectPath $projectPath `
  -executeMethod EcoWaste.Editor.CommandLineBuild.BuildAndroid `
  -buildTarget Android `
  -logFile $logFile

if ($LASTEXITCODE -ne 0) {
  Write-Error "Android build failed. See $logFile"
  exit $LASTEXITCODE
}

Write-Host "Build complete: $OutputPath"
