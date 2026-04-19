// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using LLMPrompt.Backends;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace LLMPrompt.Pages;

/// <summary>
/// The top-level page shown when the user selects "LLM Prompt".
/// Behaves as a dynamic list: as the user types in the search box the
/// single list item updates to reflect the current query. Pressing Enter
/// on that item navigates to the response page and triggers the API call.
/// </summary>
internal sealed partial class LLMPromptPage : DynamicListPage
{
    private readonly ILlmBackend _backend = BackendFactory.GetDefault();

    public LLMPromptPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "LLM Prompt";
        Name = "Ask";
        PlaceholderText = "Type your prompt and press Enter…";
    }

    public override void UpdateSearchText(string oldSearch, string newSearch) => RaiseItemsChanged();

    public override IListItem[] GetItems()
    {
        var query = SearchText;

        if (string.IsNullOrWhiteSpace(query))
        {
            return [
                new ListItem(new NoOpCommand())
                {
                    Title = "Start typing your prompt above…",
                    Subtitle = _backend.DisplayName,
                },
            ];
        }

        // Wrap the response page as the command so Command Palette navigates
        // to it — GetContent() (and the API call) only fires when selected.
        return [
            new ListItem(new LLMResponsePage(query, _backend))
            {
                Title = query,
                Subtitle = $"Ask {_backend.DisplayName}",
            },
        ];
    }
}
