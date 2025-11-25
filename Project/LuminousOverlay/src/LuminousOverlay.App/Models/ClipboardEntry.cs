using System;

namespace LuminousOverlay.Models;

public sealed class ClipboardEntry
{
    public ClipboardEntry(string text)
    {
        Text = text;
        Timestamp = DateTimeOffset.Now;
    }

    public string Text { get; }
    public DateTimeOffset Timestamp { get; }
}
