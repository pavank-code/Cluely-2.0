using LuminousOverlay.Services;
using LuminousOverlay.ViewModels;
using LuminousOverlay.Views;
using Microsoft.UI.Xaml;

namespace LuminousOverlay;

public partial class App : Application
{
    private MainWindow? _mainWindow;
    private OverlayWindow? _overlayWindow;
    private HotkeyService? _hotkeyService;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _hotkeyService = new HotkeyService();
        var overlayViewModel = new OverlayViewModel(new ClipboardService(), new NotesService(), new ScreenshotService());

        _overlayWindow = new OverlayWindow(overlayViewModel, _hotkeyService);
        _overlayWindow.Activate();

        _mainWindow = new MainWindow(overlayViewModel);
        _mainWindow.Activate();
    }
}
