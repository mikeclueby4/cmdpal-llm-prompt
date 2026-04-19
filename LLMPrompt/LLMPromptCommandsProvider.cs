// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using LLMPrompt.Backends;
using LLMPrompt.Pages;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace LLMPrompt;

public partial class LLMPromptCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;

    public LLMPromptCommandsProvider()
    {
        DisplayName = "LLM Prompt";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new LLMPromptPage()) { Title = DisplayName, Subtitle = "Ask an AI assistant" },
        ];
    }

    public override ICommandItem[] TopLevelCommands() => _commands;

    public override IFallbackCommandItem[] FallbackCommands() =>
        [new FallbackLLMCommandItem()];
}
