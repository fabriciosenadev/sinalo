namespace Sinalo.Application.Liturgy;

public enum LiturgyKind { Note, Video, Song, Other }
public sealed record LiturgyItem(string Title, string Detail, LiturgyKind Kind, string? LibraryId = null, int? SongId = null, string? SongName = null);
public sealed record LiturgyDay(string Name, List<LiturgyItem> Items);
public sealed record JaLiturgy(List<LiturgyDay> Days);

public static class JaLiturgyParser
{
    private static readonly string[] Days = ["Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado"];
    public static JaLiturgy Parse(string input)
    {
        if (input.Length > 1_048_576) throw new FormatException("O arquivo .ja excede o limite de importação.");
        var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string>? current = null;
        using var reader = new StringReader(input.TrimStart('\uFEFF'));
        while (reader.ReadLine() is { } raw)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is ';' or '#') continue;
            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                current = new(StringComparer.OrdinalIgnoreCase);
                if (!sections.TryAdd(line[1..^1].Trim(), current)) throw new FormatException("O arquivo tem seções duplicadas.");
            }
            else if (current is not null && line.IndexOf('=') is var split && split > 0)
                current.TryAdd(line[..split].Trim(), line[(split + 1)..].Trim());
        }
        if (!sections.TryGetValue("Geral", out var order)) throw new FormatException("O arquivo .ja não contém a seção Geral.");
        var result = new JaLiturgy([]);
        var count = 0;
        for (var i = 0; i < Days.Length; i++)
        {
            var name = Days[i];
            var ids = order.GetValueOrDefault((i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                ?? order.GetValueOrDefault(name) ?? order.GetValueOrDefault(name.Replace('á', 'a').Replace('ç', 'c'));
            if (ids is null) continue;
            var day = new LiturgyDay(name, []);
            foreach (var id in ids.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (++count > 2000) throw new FormatException("Há itens demais no roteiro.");
                if (!sections.TryGetValue(id, out var fields))
                { day.Items.Add(new("Referência ausente", Display(id), LiturgyKind.Other)); continue; }
                var detail = fields.GetValueOrDefault("subitem") ?? fields.GetValueOrDefault("dir") ?? "";
                var file = fields.GetValueOrDefault("dir") ?? fields.GetValueOrDefault("param1") ?? "";
                var kind = (fields.GetValueOrDefault("tipo") ?? "").ToLowerInvariant() switch
                {
                    "musica" => LiturgyKind.Song,
                    "arquivo" or "midia" or "media" when file.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) => LiturgyKind.Video,
                    "anotacao" or "annotation" or "categoria" => LiturgyKind.Note,
                    _ => LiturgyKind.Other
                };
                day.Items.Add(new(fields.GetValueOrDefault("item") is { Length: > 0 } title ? Display(title) : "Item sem título", Display(detail), kind));
            }
            if (day.Items.Count > 0) result.Days.Add(day);
        }
        if (result.Days.Count == 0) throw new FormatException("Nenhum roteiro com itens foi encontrado.");
        return result;
    }

    private static string Display(string text) => text.Length <= 2048 ? text : text[..2048] + "…";
}
