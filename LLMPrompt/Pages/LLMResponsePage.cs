// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using LLMPrompt.Backends;
using LLMPrompt.Commands;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Text;

namespace LLMPrompt.Pages;

/// <summary>
/// Displays the LLM response as rendered markdown.
/// The API call is made synchronously inside GetContent() which runs on a
/// background thread — this is safe and avoids async complexity.
/// </summary>
internal sealed partial class LLMResponsePage : ContentPage
{
    private readonly string _prompt;
    private readonly ILlmBackend _backend;

    public LLMResponsePage(string prompt, ILlmBackend backend)
    {
        _prompt = prompt;
        _backend = backend;

        Icon = new IconInfo("\uE8A5"); // Document icon
        Title = TruncateTitle(prompt);
        Name = "Response";
    }

    public override IContent[] GetContent()
    {
        // This runs on a background thread — the synchronous HTTP call is fine here.
        var response = _backend.Ask(_prompt);

        if (response.Error is not null)
        {
            return [new MarkdownContent(FormatError(response.Error))];
        }

        var markdown = FormatResponse(response);

        // "Continue in browser" action — copies the turn pair and opens the browser.
        Commands = [
            new CommandContextItem(
                new ContinueInBrowserCommand(_prompt, response.Text, _backend.ContinueUrl))
            {
                Title = "Continue in browser",
                Subtitle = $"Copies prompt + response to clipboard, opens {_backend.ContinueUrl}",
            },
        ];

        return [new MarkdownContent(markdown)];
    }

    private static string FormatResponse(LlmResponse response)
    {
        var sb = new StringBuilder();
        sb.Append(response.Text);

        if (response.Sources.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine("**Sources:**");
            sb.AppendLine();
            for (int i = 0; i < response.Sources.Count; i++)
            {
                var src = response.Sources[i];
                // Markdown hyperlinks — these are rendered as clickable links by
                // the Command Palette WebView2 markdown renderer.
                sb.AppendLine($"{i + 1}. [{EscapeMarkdown(src.Title)}]({src.Uri})");
            }
        }

        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine($"*{response.ModelId}*");

        return sb.ToString();
    }

    private static string FormatError(string error)
    {
        return $"""
            > ⚠️ **Error**
            >
            > {error}
            """;
    }

    private static string TruncateTitle(string prompt, int maxLen = 60)
    {
        if (prompt.Length <= maxLen) return prompt;
        return prompt.Substring(0, maxLen - 1) + "…";
    }

    // Escape characters that have special meaning in markdown inline contexts.
    private static string EscapeMarkdown(string text) =>
        text.Replace("[", "\\[").Replace("]", "\\]").Replace("|", "\\|");
}
