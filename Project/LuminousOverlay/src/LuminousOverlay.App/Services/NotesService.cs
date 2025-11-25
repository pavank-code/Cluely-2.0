using System.Collections.Generic;
using LuminousOverlay.Models;

namespace LuminousOverlay.Services;

public sealed class NotesService
{
    private readonly List<NoteItem> _notes = new();

    public NoteItem AddNote(string title, string body)
    {
        var note = new NoteItem(title, body);
        _notes.Insert(0, note);
        return note;
    }

    public IReadOnlyList<NoteItem> GetNotes() => _notes.AsReadOnly();
}
