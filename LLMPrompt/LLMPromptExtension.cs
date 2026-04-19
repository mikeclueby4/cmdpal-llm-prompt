// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.CommandPalette.Extensions;

namespace LLMPrompt;

// IMPORTANT: This GUID must match the ClassId in Package.appxmanifest exactly.
// Generate a new GUID (Tools > Create GUID in Visual Studio) and replace it
// in all three places: here, Package.appxmanifest <com:Class Id="...">, and
// Package.appxmanifest <CreateInstance ClassId="...">.
[Guid("d4e5f6a7-b8c9-4d0e-af12-1b2c3d4e5f60")]
[ComVisible(true)]
[ComDefaultInterface(typeof(IExtension))]
public sealed partial class LLMPromptExtension : IExtension, IDisposable
{
    private readonly ManualResetEvent _extensionDisposedEvent;
    private readonly LLMPromptCommandsProvider _provider = new();

    public LLMPromptExtension(ManualResetEvent extensionDisposedEvent)
    {
        _extensionDisposedEvent = extensionDisposedEvent;
    }

    public object? GetProvider(ProviderType providerType)
    {
        return providerType switch
        {
            ProviderType.Commands => _provider,
            _ => null,
        };
    }

    public void Dispose() => _extensionDisposedEvent.Set();
}
