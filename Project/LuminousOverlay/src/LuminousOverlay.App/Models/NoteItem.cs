using System;

namespace LuminousOverlay.Models;

public sealed class NoteItem
{
    public NoteItem(string title, string body)
    {
        Id = Guid.NewGuid();
        Title = title;
        Body = body;
        CreatedAt = DateTimeOffset.Now;
    }

    public Guid Id { get; }
    public string Title { get; }
    public string Body { get; }
    public DateTimeOffset CreatedAt { get; }
}
