// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace LLMPrompt.Backends;

/// <summary>
/// Calls the Gemini REST API directly with the google_search grounding tool.
/// API key is read fresh from HKCU\Environment\GEMINI_API_KEY on each call
/// (no in-process caching), so changes take effect without reloading the extension.
/// </summary>
public sealed class GeminiBackend : ILlmBackend
{
    // Default model — update here or expose via settings later.
    private const string DefaultModel = "gemini-2.5-flash";
    private const string ApiBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models";
    private const string EnvVarName = "GEMINI_API_KEY";

    // AI Studio is better than gemini.google.com for pasting context.
    public string ContinueUrl => "https://aistudio.google.com/app/prompts/new_chat";

    public string DisplayName => $"Gemini ({DefaultModel})";

    // A single static HttpClient is safe to reuse across calls.
    private static readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(120),
    };

    public LlmResponse Ask(string prompt)
    {
        var apiKey = ReadApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return new LlmResponse
            {
                Error = $"API key not found. Set the `{EnvVarName}` user environment variable and try again.",
            };
        }

        try
        {
            return CallApi(prompt, apiKey);
        }
        catch (HttpRequestException ex)
        {
            return new LlmResponse { Error = $"Network error: {ex.Message}" };
        }
        catch (TaskCanceledException)
        {
            return new LlmResponse { Error = "Request timed out after 120 seconds." };
        }
        catch (Exception ex)
        {
            return new LlmResponse { Error = $"Unexpected error: {ex.Message}" };
        }
    }

    // Read the API key directly from the registry so we always get the current
    // user-set value without needing to restart the extension process.
    private static string? ReadApiKey()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey("Environment");
            return key?.GetValue(EnvVarName)?.ToString();
        }
        catch
        {
            // Fall back to process environment on any registry error.
            return Environment.GetEnvironmentVariable(EnvVarName);
        }
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "JsonNode uses dynamic parsing, not reflection-based serialization")]
    private static LlmResponse CallApi(string prompt, string apiKey)
    {
        var url = $"{ApiBaseUrl}/{DefaultModel}:generateContent?key={Uri.EscapeDataString(apiKey)}";

        var requestBody = BuildRequestJson(prompt);
        var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

        // Synchronous call — acceptable because GetContent() runs on a background thread.
        var httpResponse = _http.PostAsync(url, content).GetAwaiter().GetResult();
        var responseJson = httpResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        if (!httpResponse.IsSuccessStatusCode)
        {
            return new LlmResponse
            {
                Error = $"Gemini API error {(int)httpResponse.StatusCode}: {ExtractApiError(responseJson)}",
            };
        }

        return ParseResponse(responseJson);
    }

    private static string BuildRequestJson(string prompt)
    {
        // Use JsonNode for AOT-safe, schema-less JSON construction.
        var obj = new JsonObject
        {
            ["contents"] = new JsonArray
            {
                new JsonObject
                {
                    ["role"] = "user",
                    ["parts"] = new JsonArray { new JsonObject { ["text"] = prompt } },
                },
            },
            ["tools"] = new JsonArray
            {
                new JsonObject { ["google_search"] = new JsonObject() },
            },
        };
        return obj.ToJsonString();
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "JsonNode dynamic parsing")]
    private static LlmResponse ParseResponse(string json)
    {
        var root = JsonNode.Parse(json);
        if (root is null)
            return new LlmResponse { Error = "Empty response from API." };

        // Collect all text parts from the first candidate.
        var candidate = root["candidates"]?[0];
        var parts = candidate?["content"]?["parts"]?.AsArray();

        var textBuilder = new StringBuilder();
        if (parts is not null)
        {
            foreach (var part in parts)
            {
                var text = part?["text"]?.GetValue<string>();
                if (!string.IsNullOrEmpty(text))
                    textBuilder.Append(text);
            }
        }

        // Collect grounding sources from google_search metadata.
        var sources = new List<LlmSource>();
        var chunks = candidate?["groundingMetadata"]?["groundingChunks"]?.AsArray();
        if (chunks is not null)
        {
            foreach (var chunk in chunks)
            {
                var web = chunk?["web"];
                if (web is null) continue;
                var uri = web["uri"]?.GetValue<string>() ?? string.Empty;
                var title = web["title"]?.GetValue<string>() ?? uri;
                if (!string.IsNullOrEmpty(uri))
                    sources.Add(new LlmSource { Title = title, Uri = uri });
            }
        }

        return new LlmResponse
        {
            Text = textBuilder.ToString(),
            ModelId = DefaultModel,
            Sources = sources,
        };
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "JsonNode dynamic parsing")]
    private static string ExtractApiError(string json)
    {
        try
        {
            var root = JsonNode.Parse(json);
            return root?["error"]?["message"]?.GetValue<string>() ?? json;
        }
        catch
        {
            return json;
        }
    }
}
