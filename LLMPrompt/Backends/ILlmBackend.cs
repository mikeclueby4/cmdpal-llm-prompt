using System.Collections.Generic;
// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

namespace LLMPrompt.Backends;

/// <summary>Represents the result of a single-turn LLM query.</summary>
public sealed class LlmResponse
{
    /// <summary>The main response text (may contain markdown).</summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>The model identifier that produced the response.</summary>
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Optional web sources returned by grounding tools.</summary>
    public IReadOnlyList<LlmSource> Sources { get; init; } = [];

    /// <summary>Error message if the request failed; null on success.</summary>
    public string? Error { get; init; }
}

/// <summary>A web source returned by a grounding tool (e.g. Google Search).</summary>
public sealed class LlmSource
{
    public string Title { get; init; } = string.Empty;
    public string Uri { get; init; } = string.Empty;
}

/// <summary>Contract for all LLM backend implementations.</summary>
public interface ILlmBackend
{
    /// <summary>Human-readable name shown in the UI (e.g. "Gemini 2.5 Flash").</summary>
    string DisplayName { get; }

    /// <summary>URL to open in the browser to continue a conversation.</summary>
    string ContinueUrl { get; }

    /// <summary>
    /// Sends a single-turn prompt synchronously and returns the response.
    /// This is called from a non-UI background thread.
    /// </summary>
    LlmResponse Ask(string prompt);
}
