# LLM Prompt - Unpackaged Deployment for Testing

This guide explains how to deploy and test the LLM Prompt extension locally without requiring MSIX signing or Developer Mode.

## Prerequisites

- Visual Studio 2022 or later
- .NET 9 SDK
- PowerToys Command Palette installed

## Build and Deploy

### Step 1: Build the Project

Build the project in Visual Studio:
- Select **Debug** configuration
- Press **F5** or **Ctrl+Shift+B**

Or use the command line:
```powershell
dotnet build -c Debug
```

### Step 2: Register the Extension

Run the registration script from the `LLMPrompt` folder:

```powershell
cd LLMPrompt
.\Register-Unpackaged.ps1
```

This script will:
1. Copy the manifest to the build output folder
2. Copy assets to the build output folder
3. Register the package with Windows

### Step 3: Test in Command Palette

1. Open PowerToys Command Palette (default: **Alt+Space**)
2. Look for "LLM Prompt" commands
3. Your extension should now be available!

## Unregister

To remove the unpackaged registration:

```powershell
.\Register-Unpackaged.ps1 -Unregister
```

## How It Works

This deployment method uses **sparse package registration**, which allows running Win32 apps with UWP features (like app extensions) without full MSIX packaging:

- **No code signing required** - the manifest registers from the build output folder
- **No Developer Mode required** - sparse packages work on all Windows 10+ systems
- **Debug-friendly** - just rebuild and the changes are immediately available
- **Easy cleanup** - unregister when done testing

## Development Workflow

1. Make code changes
2. Build the project (**F5** or **Ctrl+Shift+B**)
3. Restart Command Palette to see changes

> **Note:** After rebuilding, you may need to restart Command Palette or PowerToys for it to pick up the updated binary.

## Troubleshooting

### Extension not appearing in Command Palette

1. Verify registration: 
   ```powershell
   Get-AppxPackage | Where-Object { $_.Name -like "*LLMPrompt*" }
   ```

2. Check PowerToys is running and Command Palette is enabled
3. Restart PowerToys

### Build output not found

Make sure you've built the project at least once before running the registration script.

### Registration fails

- Ensure no other version of LLM Prompt is installed
- Try unregistering first: `.\Register-Unpackaged.ps1 -Unregister`
- Then register again: `.\Register-Unpackaged.ps1`

## Files

- **LLMPrompt-Unpackaged.xml** - Sparse package manifest
- **Register-Unpackaged.ps1** - Registration helper script
- **DEPLOYMENT.md** - This file
