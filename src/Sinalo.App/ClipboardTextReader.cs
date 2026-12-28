using System.Runtime.InteropServices;

namespace Sinalo.App;

public interface IClipboardTextReader { string? ReadText(); }

public sealed class ClipboardTextReader : IClipboardTextReader
{
    public string? ReadText()
    {
        try
        {
            // WPF may materialize the text before its size can be checked.
            // No HTML, files, images, clipboard writes or retries.
            if (!System.Windows.Clipboard.ContainsText(System.Windows.TextDataFormat.UnicodeText)) return null;
            var text = System.Windows.Clipboard.GetText(System.Windows.TextDataFormat.UnicodeText);
            return text.Length <= 8192 ? text : null;
        }
        catch (ExternalException) { return null; }
    }
}
