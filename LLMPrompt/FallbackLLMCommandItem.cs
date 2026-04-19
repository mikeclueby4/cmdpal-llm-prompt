// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using LLMPrompt.Backends;
using LLMPrompt.Pages;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace LLMPrompt;

/// <summary>
/// Fallback command that appears when the user types anything in Command Palette
/// with no other matching results.  Selecting it navigates to the response page.
/// </summary>
internal sealed partial class FallbackLLMCommandItem : CommandItem, IFallbackCommandItem, IFallbackHandler
{
    private readonly ILlmBackend _backend = BackendFactory.GetDefault();

    // IFallbackCommandItem requires a FallbackHandler that implements IFallbackHandler.
    // We implement IFallbackHandler on this class itself.
    public IFallbackHandler FallbackHandler => this;

    // Displayed as the item's title in the fallback list while the user types.
    public string DisplayTitle => Title;

    public FallbackLLMCommandItem()
    {
        Title = "Ask LLM: …";
        Subtitle = _backend.DisplayName;
        Command = new NoOpCommand();
    }

    // Called by Command Palette on every keystroke on the main page.
    public void UpdateQuery(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            Title = "Ask LLM: …";
            Command = new NoOpCommand();
        }
        else
        {
            Title = $"Ask: {query}";
            // When the user presses Enter, navigate to the response page.
            Command = new LLMResponsePage(query, _backend);
        }
    }
}
