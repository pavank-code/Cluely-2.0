using System.Collections.Generic;
using System.Threading.Tasks;
using LuminousOverlay.Models;
using Windows.ApplicationModel.DataTransfer;

namespace LuminousOverlay.Services;

public sealed class ClipboardService
{
    public async Task<IReadOnlyList<ClipboardEntry>?> TryCaptureAsync()
    {
        var dataPackageView = Clipboard.GetContent();
        if (!dataPackageView.Contains(StandardDataFormats.Text))
        {
            return null;
        }

        var text = await dataPackageView.GetTextAsync();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return new List<ClipboardEntry> { new(text.Trim()) };
    }
}
