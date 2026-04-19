# Register the unpackaged app with Command Palette
param(
    [switch]$Unregister
)

$binPath = Join-Path $PSScriptRoot "bin\Debug\net9.0-windows10.0.26100.0"
$manifestSource = Join-Path $PSScriptRoot "LLMPrompt-Unpackaged.xml"
$manifestDest = Join-Path $binPath "AppxManifest.xml"
$assetsSource = Join-Path $PSScriptRoot "Assets"
$assetsDest = Join-Path $binPath "Assets"

if ($Unregister) {
    Write-Host "Unregistering LLM Prompt..."
    if (Test-Path $manifestDest) {
        Add-AppxPackage -Unregister $manifestDest -ErrorAction SilentlyContinue
    }
    Write-Host "Unregistered successfully."
} else {
    Write-Host "Preparing unpackaged deployment..."

    # Make sure the bin path exists
    if (-not (Test-Path $binPath)) {
        Write-Error "Build output not found at: $binPath"
        Write-Error "Please build the project first."
        exit 1
    }

    # Copy manifest to bin folder
    Write-Host "Copying manifest to build output..."
    Copy-Item $manifestSource $manifestDest -Force

    # Copy assets to bin folder
    Write-Host "Copying assets to build output..."
    if (Test-Path $assetsSource) {
        Copy-Item $assetsSource $assetsDest -Recurse -Force
    }

    # Register the package
    Write-Host "Registering LLM Prompt..."
    Write-Host "  Location: $binPath"
    Add-AppxPackage -Register $manifestDest

    Write-Host ""
    Write-Host "Registration complete!" -ForegroundColor Green
    Write-Host "You can now find 'LLM Prompt' in Command Palette."
    Write-Host ""
    Write-Host "To unregister, run:" -ForegroundColor Yellow
    Write-Host "  .\Register-Unpackaged.ps1 -Unregister"
}
