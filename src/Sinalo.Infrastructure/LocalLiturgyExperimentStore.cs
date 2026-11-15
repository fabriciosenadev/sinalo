using System.Text;
using System.Text.Json;
using Sinalo.Application.Liturgy;

namespace Sinalo.Infrastructure;

public sealed class LocalLiturgyExperimentStore(string path)
{
    public static async Task<JaLiturgy> ImportAsync(string source)
    {
        const int maxBytes = 1_048_576;
        await using var stream = File.OpenRead(source);
        if (stream.Length > maxBytes) throw new FormatException("O arquivo .ja excede 1 MB.");
        var bytes = new byte[(int)stream.Length];
        await stream.ReadExactlyAsync(bytes).ConfigureAwait(false);
        if (stream.ReadByte() != -1) throw new IOException("O arquivo foi alterado durante a leitura.");
        string content;
        try { content = new UTF8Encoding(false, true).GetString(bytes); }
        catch (DecoderFallbackException)
        { content = CodePagesEncodingProvider.Instance.GetEncoding(1252)!.GetString(bytes); }
        return JaLiturgyParser.Parse(content);
    }

    public async Task<JaLiturgy?> LoadAsync()
    {
        if (!File.Exists(path)) return null;
        await using var input = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<JaLiturgy>(input).ConfigureAwait(false)
            ?? throw new InvalidDataException("A liturgia local não pôde ser lida.");
    }

    public async Task SaveAsync(JaLiturgy value)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(value)).ConfigureAwait(false);
            File.Move(temporary, path, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }
}
