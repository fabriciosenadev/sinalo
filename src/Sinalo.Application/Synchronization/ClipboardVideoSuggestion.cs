using System.Text;
using System.Text.RegularExpressions;

namespace Sinalo.Application.Synchronization;

public sealed partial class ClipboardVideoSuggestion
{
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    private readonly Queue<string> _order = new();
    public string? PendingUrl { get; private set; }
    public string? PendingId { get; private set; }

    public static Uri ValidateProviderUrl(string text)
    {
        if (!Uri.TryCreate(text.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            uri.Host is not ("youtube.com" or "www.youtube.com" or "m.youtube.com" or "youtu.be"))
            throw new ArgumentException("Cole um link HTTPS de vídeo do YouTube.");
        return uri;
    }

    public static string? VideoId(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length > 8192 ||
            Encoding.UTF8.GetByteCount(text) > 8192 || text.Trim().Any(char.IsWhiteSpace)) return null;
        Uri uri;
        try { uri = ValidateProviderUrl(text); } catch (ArgumentException) { return null; }
        if (!string.IsNullOrEmpty(uri.UserInfo) || !uri.IsDefaultPort) return null;
        var parts = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        string? id = null;
        if (uri.Host == "youtu.be" && parts.Length == 1) id = parts[0];
        else if (uri.Host != "youtu.be")
        {
            if (uri.AbsolutePath == "/watch")
            {
                var values = uri.Query.TrimStart('?').Split('&')
                    .Where(x => x.StartsWith("v=", StringComparison.Ordinal)).ToArray();
                if (values.Length == 1) id = values[0][2..];
            }
            else if (parts.Length == 2 && parts[0] is "shorts" or "live" or "embed") id = parts[1];
        }
        return id is not null && IdPattern().IsMatch(id) ? id : null;
    }

    public bool Offer(string? text)
    {
        Clear();
        var id = VideoId(text);
        if (id is null || !_seen.Add(id)) return false;
        _order.Enqueue(id);
        if (_order.Count > 100) _seen.Remove(_order.Dequeue());
        PendingId = id;
        PendingUrl = "https://www.youtube.com/watch?v=" + id;
        return true;
    }
    public bool Matches(string? text) => PendingId is not null && VideoId(text) == PendingId;
    public void Clear() { PendingUrl = null; PendingId = null; }
    [GeneratedRegex("^[A-Za-z0-9_-]{11}$", RegexOptions.CultureInvariant)]
    private static partial Regex IdPattern();
}
