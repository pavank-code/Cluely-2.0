using LuminousOverlay.ViewModels;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace LuminousOverlay;

public sealed partial class MainWindow : Window
{
    public MainWindow(OverlayViewModel overlayViewModel)
    {
        InitializeComponent();
        DataContext = overlayViewModel;

        Title = "Luminous Overlay";
        EnsurePresenter();
    }

    private void EnsurePresenter()
    {
        var hWnd = WindowNative.GetWindowHandle(this);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);
        appWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
    }
}
