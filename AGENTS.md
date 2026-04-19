# LLMPrompt — Agent Guidelines

PowerToys Command Palette extension that calls LLM backends and renders responses as markdown. Single-turn only; no persistent conversation state.

## Architecture

```
LLMPromptExtension          IExtension COM entry point (GUID d4e5f6a7-…)
LLMPromptCommandsProvider   CommandProvider — top-level + fallback commands
Pages/LLMPromptPage         DynamicListPage — user types prompt, Enter navigates to response
Pages/LLMResponsePage       ContentPage — calls backend, renders MarkdownContent + sources
FallbackLLMCommandItem      CommandItem + IFallbackCommandItem + IFallbackHandler
Commands/ContinueInBrowserCommand   Copies XML turn pair to clipboard, opens provider URL
Backends/ILlmBackend        Contract: DisplayName, ContinueUrl, Ask(prompt) → LlmResponse
Backends/GeminiBackend      Raw HTTPS to Gemini API with google_search grounding tool
Backends/BackendFactory     Returns singleton backend; swap here when adding providers
```

## Build & Deploy

```powershell
# Restore (only needed after package changes)
dotnet restore LLMPrompt.sln

# Build
dotnet build LLMPrompt.sln -c Debug -p:Platform=x64

# Generate placeholder assets (run once if Assets/ PNGs are missing)
.\setup-assets.ps1

# Deploy: Build > Deploy LLMPrompt in Visual Studio (MSIX sideload)
# Then open Command Palette and type "Reload" to pick up the extension.
```

## Key Conventions

- **No LLM SDKs** — all backends use raw `HttpClient` HTTPS calls. Do not add SDK packages.
- **API keys from registry** — read `HKCU\Environment` via `Registry.CurrentUser.OpenSubKey("Environment")?.GetValue(...)` on every call (not `Environment.GetEnvironmentVariable`). This avoids needing to restart the extension after key changes.
- **AOT-safe JSON** — use `JsonNode`/`JsonObject`/`JsonArray` for dynamic parsing. No reflection-based serialization. Suppress unavoidable IL2026/IL3050 with `[UnconditionalSuppressMessage]` on the specific method.
- **Synchronous `Ask()`** — `ILlmBackend.Ask()` is blocking; `LLMResponsePage.GetContent()` runs it on the thread provided by the framework. Do not make `Ask()` async.
- **`IFallbackCommandItem` pattern** — extend `CommandItem` (not `FallbackCommandItem`), implement `IFallbackCommandItem` + `IFallbackHandler` directly, expose `FallbackHandler => this` and `DisplayTitle => Title`.
- **`DynamicListPage`** — override `UpdateSearchText(string oldVal, string newVal)` and read `SearchText`; `GetItems()` takes no parameters.
- **Project locale** — `<DefaultLanguage>en-us</DefaultLanguage>` is set in the csproj to override system locale for MSIX packaging.

## Adding a Backend

1. Create `Backends/<Name>Backend.cs` implementing `ILlmBackend`.
2. Read the API key from `Registry.CurrentUser.OpenSubKey("Environment")`.
3. Set `ContinueUrl` to the provider's new-chat URL.
4. Update `BackendFactory.GetDefault()` to return the new backend (or add selection logic).
5. Add the env-var name to this file's "Environment Variables" section below.

## Environment Variables (HKCU\Environment)

| Variable | Backend |
|---|---|
| `GEMINI_API_KEY` | GeminiBackend |

## Extension GUID

`d4e5f6a7-b8c9-4d0e-af12-1b2c3d4e5f60` — appears in `LLMPromptExtension.cs` `[Guid]` attribute AND both `<com:Class Id>` and `<CreateInstance ClassId>` in `Package.appxmanifest`. Change all three together.
