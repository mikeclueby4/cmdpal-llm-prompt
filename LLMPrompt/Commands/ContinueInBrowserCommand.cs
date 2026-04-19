// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Diagnostics;

namespace LLMPrompt.Commands;

/// <summary>
/// Copies the prompt + response turn pair to clipboard as XML-tagged text,
/// then opens the provider's web UI so the user can continue the conversation.
///
/// Clipboard format:
/// <![CDATA[
///   <user>
///   {prompt}
///   </user>
///   <assistant>
///   {response}
///   </assistant>
/// ]]>
/// </summary>
internal sealed partial class ContinueInBrowserCommand : InvokableCommand
{
    private readonly string _clipboardText;
    private readonly string _url;

    public ContinueInBrowserCommand(string prompt, string response, string url)
    {
        _url = url;
        _clipboardText = $"<user>\n{prompt}\n</user>\n<assistant>\n{response}\n</assistant>";
        Name = "Continue in browser";
        Icon = new IconInfo("\uE8A7"); // Globe icon
    }

    public override ICommandResult Invoke()
    {
        // Toolkit's ClipboardHelper works correctly from MTA threads.
        Microsoft.CommandPalette.Extensions.Toolkit.ClipboardHelper.SetText(_clipboardText);

        // Open the URL in the user's default browser.
        Process.Start(new ProcessStartInfo(_url) { UseShellExecute = true });

        return CommandResult.Hide();
    }
}
