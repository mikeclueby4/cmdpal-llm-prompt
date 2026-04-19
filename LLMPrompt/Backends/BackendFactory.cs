// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

namespace LLMPrompt.Backends;

/// <summary>
/// Returns the active backend based on runtime configuration.
/// Currently always returns Gemini; extend this to support
/// Anthropic, OpenAI, Ollama, and OpenRouter later.
/// </summary>
public static class BackendFactory
{
    private static ILlmBackend? _cached;

    public static ILlmBackend GetDefault()
    {
        // TODO: Read provider selection from extension settings.
        // For now, always return the Gemini backend.
        return _cached ??= new GeminiBackend();
    }
}
