using System.Text.Json;
using Sinalo.Application.Liturgy;

namespace Sinalo.Infrastructure;

public sealed class LocalLiturgyStore(string path, string? legacyPath = null) : ILiturgyStore
{
    private readonly SemaphoreSlim _gate = new(1,1);
    private const int MaximumBytes = 1_048_576;
    public sealed record Document(int SchemaVersion, JaLiturgy Liturgy);
    public async Task<JaLiturgy?> LoadAsync(CancellationToken token = default)
    {
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (File.Exists(path)) return await ReadAsync(path, token).ConfigureAwait(false);
            if (legacyPath is null || !File.Exists(legacyPath)) return null;
            var bytes = await ReadBytesAsync(legacyPath, token).ConfigureAwait(false);
            var value = JsonSerializer.Deserialize<JaLiturgy>(bytes) ?? throw new InvalidDataException("O roteiro experimental não pôde ser lido.");
            LiturgyEditor.Validate(value);
            await WriteAsync(value, token).ConfigureAwait(false);
            return value;
        }
        finally { _gate.Release(); }
    }
    public async Task SaveAsync(JaLiturgy value, CancellationToken token = default)
    {
        LiturgyEditor.Validate(value);
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try { if (File.Exists(path)) await ReadAsync(path, token).ConfigureAwait(false); await WriteAsync(value, token).ConfigureAwait(false); }
        finally { _gate.Release(); }
    }
    private static async Task<byte[]> ReadBytesAsync(string file, CancellationToken token)
    {
        await using var stream = File.OpenRead(file);
        if (stream.Length > MaximumBytes) throw new InvalidDataException("Liturgia acima de 1 MiB.");
        var bytes = new byte[(int)stream.Length];
        await stream.ReadExactlyAsync(bytes, token).ConfigureAwait(false);
        if (stream.ReadByte() != -1) throw new IOException("O arquivo mudou durante a leitura.");
        return bytes;
    }
    private static async Task<JaLiturgy> ReadAsync(string file, CancellationToken token)
    {
        var bytes=await ReadBytesAsync(file,token).ConfigureAwait(false);
        using(var json=JsonDocument.Parse(bytes))
        {
            var root=json.RootElement.GetProperty("Liturgy");
            static void RequireId(JsonElement item)
            {if(!item.TryGetProperty("Id",out var id)||id.ValueKind!=JsonValueKind.String||string.IsNullOrWhiteSpace(id.GetString()))throw new InvalidDataException("Liturgia definitiva sem identificadores. Arquivo preservado.");}
            RequireId(root);
            foreach(var day in root.GetProperty("Days").EnumerateArray())
            {RequireId(day);foreach(var item in day.GetProperty("Items").EnumerateArray())RequireId(item);}
        }
        var doc = JsonSerializer.Deserialize<Document>(bytes) ?? throw new InvalidDataException("Liturgia inválida.");
        if (doc.SchemaVersion != 1) throw new InvalidDataException("Versão da Liturgia não suportada. Arquivo preservado; não será sobrescrito.");
        if (doc.Liturgy is null) throw new InvalidDataException("Liturgia sem roteiro.");
        LiturgyEditor.Validate(doc.Liturgy); return doc.Liturgy;
    }
    private async Task WriteAsync(JaLiturgy value, CancellationToken token)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new Document(1,value));
        if (bytes.Length > MaximumBytes) throw new InvalidDataException("Liturgia acima de 1 MiB.");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllBytesAsync(temp,bytes,token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if (File.Exists(path)) File.Replace(temp,path,path+".bak");
            else File.Move(temp,path);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
    public async Task<JaLiturgy> ImportAsync(string source, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var value = await LocalLiturgyExperimentStore.ImportAsync(source).ConfigureAwait(false);
        LiturgyEditor.Validate(value); return value;
    }
}
