using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LuminousOverlay.Models;
using LuminousOverlay.Services;
using Microsoft.UI.Xaml;

namespace LuminousOverlay.ViewModels;

public partial class OverlayViewModel : ObservableObject
{
    private readonly ClipboardService _clipboardService;
    private readonly NotesService _notesService;
    private readonly ScreenshotService _screenshotService;

    public OverlayViewModel()
        : this(new ClipboardService(), new NotesService(), new ScreenshotService())
    {
    }

    public OverlayViewModel(ClipboardService clipboardService, NotesService notesService, ScreenshotService screenshotService)
    {
        _clipboardService = clipboardService;
        _notesService = notesService;
        _screenshotService = screenshotService;

        ClipboardItems = new ObservableCollection<ClipboardEntry>();
        Notes = new ObservableCollection<NoteItem>(_notesService.GetNotes());

        BringToFrontCommand = new RelayCommand(() => BringToFrontRequested?.Invoke());
        ToggleSearchCommand = new RelayCommand(() => IsSearchOpen = !IsSearchOpen);
        AddNoteCommand = new AsyncRelayCommand(AddNoteAsync);
        CaptureScreenshotCommand = new AsyncRelayCommand(CaptureScreenshotAsync);
    }

    public ObservableCollection<ClipboardEntry> ClipboardItems { get; }

    public ObservableCollection<NoteItem> Notes { get; }

    public RelayCommand BringToFrontCommand { get; }
    public RelayCommand ToggleSearchCommand { get; }
    public IAsyncRelayCommand AddNoteCommand { get; }
    public IAsyncRelayCommand CaptureScreenshotCommand { get; }

    public event Action? BringToFrontRequested;
    public event Action<bool>? ClickThroughRequested;
    public event Action<bool>? VisibilityRequested;
    public event Action<bool>? AlwaysOnTopRequested;

    private bool _isOverlayVisible = true;
    public bool IsOverlayVisible
    {
        get => _isOverlayVisible;
        set
        {
            if (SetProperty(ref _isOverlayVisible, value))
            {
                VisibilityRequested?.Invoke(value);
            }
        }
    }

    private bool _isClickThroughEnabled;
    public bool IsClickThroughEnabled
    {
        get => _isClickThroughEnabled;
        set
        {
            if (SetProperty(ref _isClickThroughEnabled, value))
            {
                ClickThroughRequested?.Invoke(value);
            }
        }
    }

    private bool _isSearchOpen;
    public bool IsSearchOpen
    {
        get => _isSearchOpen;
        set => SetProperty(ref _isSearchOpen, value);
    }

    private bool _isScreenshotPanelOpen = true;
    public bool IsScreenshotPanelOpen
    {
        get => _isScreenshotPanelOpen;
        set
        {
            if (SetProperty(ref _isScreenshotPanelOpen, value))
            {
                OnPanelChanged();
            }
        }
    }

    private bool _isClipboardPanelOpen = true;
    public bool IsClipboardPanelOpen
    {
        get => _isClipboardPanelOpen;
        set
        {
            if (SetProperty(ref _isClipboardPanelOpen, value))
            {
                OnPanelChanged();
            }
        }
    }

    private bool _isNotesPanelOpen = true;
    public bool IsNotesPanelOpen
    {
        get => _isNotesPanelOpen;
        set
        {
            if (SetProperty(ref _isNotesPanelOpen, value))
            {
                OnPanelChanged();
            }
        }
    }

    private bool _isSettingsPanelOpen;
    public bool IsSettingsPanelOpen
    {
        get => _isSettingsPanelOpen;
        set
        {
            if (SetProperty(ref _isSettingsPanelOpen, value))
            {
                OnPanelChanged();
            }
        }
    }

    private bool _isAlwaysOnTop = true;
    public bool IsAlwaysOnTop
    {
        get => _isAlwaysOnTop;
        set
        {
            if (SetProperty(ref _isAlwaysOnTop, value))
            {
                AlwaysOnTopRequested?.Invoke(value);
            }
        }
    }

    private string _draftNote = string.Empty;
    public string DraftNote
    {
        get => _draftNote;
        set => SetProperty(ref _draftNote, value);
    }

    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public Visibility ScreenshotPanelVisibility => IsScreenshotPanelOpen ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ClipboardPanelVisibility => IsClipboardPanelOpen ? Visibility.Visible : Visibility.Collapsed;
    public Visibility NotesPanelVisibility => IsNotesPanelOpen ? Visibility.Visible : Visibility.Collapsed;
    public Visibility SettingsPanelVisibility => IsSettingsPanelOpen ? Visibility.Visible : Visibility.Collapsed;

    private void OnPanelChanged()
    {
        OnPropertyChanged(nameof(ScreenshotPanelVisibility));
        OnPropertyChanged(nameof(ClipboardPanelVisibility));
        OnPropertyChanged(nameof(NotesPanelVisibility));
        OnPropertyChanged(nameof(SettingsPanelVisibility));
    }

    private Task AddNoteAsync()
    {
        if (string.IsNullOrWhiteSpace(DraftNote))
        {
            return Task.CompletedTask;
        }

        var note = _notesService.AddNote("Quick Note", DraftNote.Trim());
        Notes.Insert(0, note);
        DraftNote = string.Empty;

        return Task.CompletedTask;
    }

    private async Task CaptureScreenshotAsync()
    {
        await _screenshotService.CaptureRegionAsync();
    }

    public async Task RefreshClipboardAsync()
    {
        var entries = await _clipboardService.TryCaptureAsync();
        if (entries is null)
        {
            return;
        }

        ClipboardItems.Clear();
        foreach (var entry in entries)
        {
            ClipboardItems.Add(entry);
        }
    }
    public void AttachWindowHandle(IntPtr hwnd) => _screenshotService.InitializeWithWindow(hwnd);
}
