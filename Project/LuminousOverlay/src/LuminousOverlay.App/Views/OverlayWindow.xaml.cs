using System;
using System.Runtime.InteropServices;
using LuminousOverlay.Extensions;
using LuminousOverlay.Interop;
using LuminousOverlay.Services;
using LuminousOverlay.ViewModels;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace LuminousOverlay.Views;

public sealed partial class OverlayWindow : Window
{
    private readonly OverlayViewModel _viewModel;
    private readonly HotkeyService _hotkeyService;
    private IntPtr _hWnd;
    private IntPtr _originalWndProc;
    private readonly Win32.WndProc _wndProcDelegate;
    private DispatcherQueue? _dispatcherQueue;
    private bool _isInitialized;

    public OverlayWindow(OverlayViewModel viewModel, HotkeyService hotkeyService)
    {
        InitializeComponent();
        SetTitleBar(DragRegion);
        _viewModel = viewModel;
        _hotkeyService = hotkeyService;
        _wndProcDelegate = CustomWindowProc;

        DataContext = viewModel;
        viewModel.BringToFrontRequested += BringToFront;
        viewModel.ClickThroughRequested += ToggleClickThrough;
        viewModel.VisibilityRequested += ToggleVisibility;
        viewModel.AlwaysOnTopRequested += ApplyAlwaysOnTop;

        Activated += OverlayWindow_Activated;
        Closed += OverlayWindow_Closed;
    }

    private void InitializeWindow()
    {
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        _hWnd = WindowNative.GetWindowHandle(this);
        if (_hWnd == IntPtr.Zero)
        {
            return;
        }

        _hotkeyService.Initialize(_hWnd);

        // Layer the window with WS_EX_LAYERED so we can alpha blend the XAML surface and WS_EX_TOOLWINDOW
        // so it remains hidden from Alt+Tab. WS_EX_TOPMOST keeps the overlay above fullscreen apps when enabled.
        var style = Win32.GetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE).ToInt64();
        style |= Win32.WS_EX_LAYERED | Win32.WS_EX_TOOLWINDOW;
        if (_viewModel.IsAlwaysOnTop)
        {
            style |= Win32.WS_EX_TOPMOST;
        }
        Win32.SetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE, new IntPtr(style));

        if (_originalWndProc == IntPtr.Zero)
        {
            var newWndProc = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate);
            _originalWndProc = Win32.SetWindowLongPtr(_hWnd, Win32.GWL_WNDPROC, newWndProc);
        }

        InitializeBackdrop();
        ConfigureAppWindow();
        _viewModel.RefreshClipboardAsync().FireAndForget();
        _viewModel.AttachWindowHandle(_hWnd);
        ApplyAlwaysOnTop(_viewModel.IsAlwaysOnTop);
        _isInitialized = true;
    }

    private void OverlayWindow_Activated(object sender, WindowActivatedEventArgs args)
    {
        if (!_isInitialized)
        {
            InitializeWindow();
        }

        if (args.WindowActivationState == WindowActivationState.Deactivated && _viewModel.IsClickThroughEnabled)
        {
            ToggleClickThrough(true);
        }
    }

    private void OverlayWindow_Closed(object sender, WindowEventArgs args)
    {
        _viewModel.BringToFrontRequested -= BringToFront;
        _viewModel.ClickThroughRequested -= ToggleClickThrough;
        _viewModel.VisibilityRequested -= ToggleVisibility;
        _viewModel.AlwaysOnTopRequested -= ApplyAlwaysOnTop;
        _hotkeyService.Dispose();
        if (_originalWndProc != IntPtr.Zero)
        {
            Win32.SetWindowLongPtr(_hWnd, Win32.GWL_WNDPROC, _originalWndProc);
        }
    }

    private IntPtr CustomWindowProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == Win32.WM_HOTKEY && _hotkeyService.TryTranslateHotkey(wParam, out var hotkey))
        {
            _dispatcherQueue?.TryEnqueue(() => HandleHotkey(hotkey));
            return IntPtr.Zero;
        }

        return Win32.CallWindowProc(_originalWndProc, hWnd, (uint)msg, wParam, lParam);
    }

    private void HandleHotkey(OverlayHotkey action)
    {
        switch (action)
        {
            case OverlayHotkey.ToggleOverlay:
                _viewModel.IsOverlayVisible = !_viewModel.IsOverlayVisible;
                break;
            case OverlayHotkey.ToggleClickThrough:
                _viewModel.IsClickThroughEnabled = !_viewModel.IsClickThroughEnabled;
                break;
            case OverlayHotkey.OpenSearch:
                _viewModel.IsSearchOpen = true;
                break;
        }
    }

    private void ToggleVisibility(bool isVisible)
    {
        if (!_isInitialized && isVisible)
        {
            InitializeWindow();
        }

        if (isVisible)
        {
            AppWindow.Show();
            BringToFront();
        }
        else
        {
            AppWindow.Hide();
        }
    }

    private void ToggleClickThrough(bool isEnabled)
    {
        if (_hWnd == IntPtr.Zero)
        {
            return;
        }

        // WS_EX_TRANSPARENT makes the layered window ignore mouse messages so the user can keep the glass UI visible while interacting with apps beneath it.
        var style = Win32.GetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE).ToInt64();
        if (isEnabled)
        {
            style |= Win32.WS_EX_TRANSPARENT;
        }
        else
        {
            style &= ~Win32.WS_EX_TRANSPARENT;
        }

        Win32.SetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE, new IntPtr(style));
    }

    private void BringToFront()
    {
        if (_hWnd == IntPtr.Zero)
        {
            return;
        }

        var insertAfter = new IntPtr(_viewModel.IsAlwaysOnTop ? Win32.HWND_TOPMOST : Win32.HWND_NOTOPMOST);
        Win32.SetWindowPos(_hWnd, insertAfter, 0, 0, 0, 0, Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
    }

    private void ApplyAlwaysOnTop(bool isEnabled)
    {
        if (_hWnd == IntPtr.Zero)
        {
            return;
        }

        var style = Win32.GetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE).ToInt64();
        if (isEnabled)
        {
            style |= Win32.WS_EX_TOPMOST;
        }
        else
        {
            style &= ~Win32.WS_EX_TOPMOST;
        }

        Win32.SetWindowLongPtr(_hWnd, Win32.GWL_EXSTYLE, new IntPtr(style));
        var insertAfter = new IntPtr(isEnabled ? Win32.HWND_TOPMOST : Win32.HWND_NOTOPMOST);
        Win32.SetWindowPos(_hWnd, insertAfter, 0, 0, 0, 0, Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
    }

    private void ConfigureAppWindow()
    {
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(_hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);
        appWindow.Title = "Luminous Overlay";
        appWindow.SetPresenter(AppWindowPresenterKind.Default);
        appWindow.Resize(new Windows.Graphics.SizeInt32 { Width = 420, Height = 520 });
        if (appWindow.TitleBar is AppWindowTitleBar titleBar)
        {
            titleBar.ExtendsContentIntoTitleBar = true;
            titleBar.ButtonBackgroundColor = Windows.UI.Color.FromArgb(0, 0, 0, 0);
            titleBar.ButtonInactiveBackgroundColor = Windows.UI.Color.FromArgb(0, 0, 0, 0);
        }
    }

    private void InitializeBackdrop()
    {
        if (MicaBackdrop.IsSupported())
        {
            SystemBackdrop = new MicaBackdrop();
        }
        else if (DesktopAcrylicBackdrop.IsSupported())
        {
            SystemBackdrop = new DesktopAcrylicBackdrop();
        }
    }
}
