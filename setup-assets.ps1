# Generate placeholder PNG assets required by the MSIX package.
# Run this script once from the repository root before building.
# Replace these with real artwork before publishing.

param(
    [string]$AssetsDir = "$PSScriptRoot\LLMPrompt\Assets"
)

# Minimal 1x1 transparent PNG (valid PNG file for build/deploy purposes).
$minimalPng = [Convert]::FromBase64String(
    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAAC0lEQVQI12NgAAIABQ" +
    "AABjkB6QAAAABJRU5ErkJggg==")

$assets = @(
    "StoreLogo.png",
    "SplashScreen.scale-200.png",
    "LockScreenLogo.scale-200.png",
    "Square150x150Logo.scale-200.png",
    "Square44x44Logo.scale-200.png",
    "Square44x44Logo.targetsize-24_altform-unplated.png",
    "Wide310x150Logo.scale-200.png"
)

if (-not (Test-Path $AssetsDir)) {
    New-Item -ItemType Directory -Path $AssetsDir | Out-Null
}

foreach ($asset in $assets) {
    $path = Join-Path $AssetsDir $asset
    if (-not (Test-Path $path)) {
        [IO.File]::WriteAllBytes($path, $minimalPng)
        Write-Host "Created placeholder: $path"
    } else {
        Write-Host "Already exists, skipping: $path"
    }
}

Write-Host "`nDone. Replace placeholder images with real artwork before publishing."
