using System;
using System.Threading.Tasks;
using Windows.Graphics.Capture;
using Windows.Storage;
using WinRT.Interop;

namespace LuminousOverlay.Services;

public sealed class ScreenshotService
{
    private IntPtr _windowHandle;

    public void InitializeWithWindow(IntPtr hwnd)
    {
        _windowHandle = hwnd;
    }

    public async Task CaptureRegionAsync()
    {
        if (_windowHandle == IntPtr.Zero)
        {
            return;
        }

        var picker = new GraphicsCapturePicker();
        InitializeWithWindow.Initialize(picker, _windowHandle);
        var item = await picker.PickSingleItemAsync();
        if (item is null)
        {
            return;
        }

        // Placeholder: In a full implementation you would pipe the frames from GraphicsCaptureItem into
        // Direct3D and persist them. We persist the selection intent by dropping a placeholder file entry.
        var localFolder = ApplicationData.Current.LocalFolder;
        var file = await localFolder.CreateFileAsync($"LuminousOverlay_{DateTimeOffset.Now:yyyyMMdd_HHmmss}.txt", CreationCollisionOption.ReplaceExisting);
        await FileIO.WriteTextAsync(file, $"Captured {item.DisplayName} via GraphicsCapturePicker at {DateTimeOffset.Now}. Integrate Direct3D pipeline to save bitmap.");
    }
}
