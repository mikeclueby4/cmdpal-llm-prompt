// Copyright (c) Mike Christiansen
// Licensed under the MIT license.

using Microsoft.CommandPalette.Extensions;
using Shmuelie.WinRTServer;
using Shmuelie.WinRTServer.CsWinRT;
using System;
using System.Threading;

namespace LLMPrompt;

public class Program
{
    [MTAThread]
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "-RegisterProcessAsComServer")
        {
            global::Shmuelie.WinRTServer.ComServer server = new();

            ManualResetEvent extensionDisposedEvent = new(false);

            // We instantiate a single extension instance and return it every time
            // the host asks — this ensures only one instance is alive at a time.
            LLMPromptExtension extensionInstance = new(extensionDisposedEvent);
            server.RegisterClass<LLMPromptExtension, IExtension>(() => extensionInstance);
            server.Start();

            // Block the main thread until the extension is disposed by the host.
            extensionDisposedEvent.WaitOne();
            server.Stop();
            server.UnsafeDispose();
        }
        else
        {
            Console.WriteLine("Not being launched as a COM Extension — exiting.");
        }
    }
}
