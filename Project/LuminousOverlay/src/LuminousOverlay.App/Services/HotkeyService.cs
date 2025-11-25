using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using LuminousOverlay.Interop;

namespace LuminousOverlay.Services;

public enum OverlayHotkey
{
    ToggleOverlay = 1,
    ToggleClickThrough = 2,
    OpenSearch = 3
}

public sealed class HotkeyService : IDisposable
{
    private readonly Dictionary<int, OverlayHotkey> _hotkeyMap = new();
    private IntPtr _windowHandle;
    private bool _registered;

    public void Initialize(IntPtr windowHandle)
    {
        _windowHandle = windowHandle;
        RegisterDefaults();
    }

    private void RegisterDefaults()
    {
        if (_registered || _windowHandle == IntPtr.Zero)
        {
            return;
        }

        RegisterHotkey(OverlayHotkey.ToggleOverlay, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_NOREPEAT, 0x20); // Space
        RegisterHotkey(OverlayHotkey.ToggleClickThrough, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_NOREPEAT, 0x54); // T
        RegisterHotkey(OverlayHotkey.OpenSearch, Win32.MOD_CONTROL | Win32.MOD_ALT | Win32.MOD_NOREPEAT, 0x46); // F

        _registered = true;
    }

    private void RegisterHotkey(OverlayHotkey action, uint modifiers, uint key)
    {
        var id = (int)action;
        if (Win32.RegisterHotKey(_windowHandle, id, modifiers, key))
        {
            _hotkeyMap[id] = action;
        }
        else
        {
            throw new InvalidOperationException($"Unable to register hotkey {action}: {Marshal.GetLastWin32Error()}");
        }
    }

    public bool TryTranslateHotkey(IntPtr wParam, out OverlayHotkey action)
    {
        var id = wParam.ToInt32();
        return _hotkeyMap.TryGetValue(id, out action);
    }

    public void Dispose()
    {
        if (!_registered)
        {
            return;
        }

        foreach (var key in _hotkeyMap.Keys)
        {
            Win32.UnregisterHotKey(_windowHandle, key);
        }

        _hotkeyMap.Clear();
        _registered = false;
    }
}
