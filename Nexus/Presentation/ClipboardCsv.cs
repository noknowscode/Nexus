using Microsoft.UI.Dispatching;
using Windows.ApplicationModel.DataTransfer;

namespace Nexus.Presentation;

/// <summary>Copies a CSV table to the system clipboard (the COPY CSV actions).</summary>
public static class ClipboardCsv
{
    private static DispatcherQueue? _ui;

    /// <summary>Called once from the UI thread at startup; MVUX commands run off it.</summary>
    public static void Initialize(DispatcherQueue ui) => _ui = ui;

    public static Task CopyAsync(string header, IEnumerable<string> rows)
    {
        var text = string.Join(Environment.NewLine, rows.Prepend(header));
        var done = new TaskCompletionSource();

        void Copy()
        {
            try
            {
                var package = new DataPackage();
                package.SetText(text);
                Clipboard.SetContent(package);
                done.SetResult();
            }
            catch (Exception ex)
            {
                done.SetException(ex);
            }
        }

        if (_ui is null || _ui.HasThreadAccess)
        {
            Copy();
        }
        else if (!_ui.TryEnqueue(Copy))
        {
            done.SetException(new InvalidOperationException("The UI thread is not available."));
        }
        return done.Task;
    }
}
