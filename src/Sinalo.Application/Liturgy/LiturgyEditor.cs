namespace Sinalo.Application.Liturgy;

public interface ILiturgyStore
{
    Task<JaLiturgy?> LoadAsync(CancellationToken token = default);
    Task SaveAsync(JaLiturgy value, CancellationToken token = default);
    Task<JaLiturgy> ImportAsync(string path, CancellationToken token = default);
}

public static class LiturgyEditor
{
    public static readonly string[] DayNames = ["Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado"];
    public static void Validate(JaLiturgy value)
    {
        if (value.Days is null || string.IsNullOrWhiteSpace(value.Id) || value.Days.Count > 7) throw new FormatException("Roteiro inválido.");
        var ids = new HashSet<string>(StringComparer.Ordinal) { value.Id };
        var days = new HashSet<string>(StringComparer.Ordinal);
        var count = 0;
        foreach (var day in value.Days)
        {
            if (day is null || !DayNames.Contains(day.Name) || !days.Add(day.Name) || string.IsNullOrWhiteSpace(day.Id) || !ids.Add(day.Id) || day.Items is null) throw new FormatException("Dias inválidos ou repetidos.");
            foreach (var item in day.Items)
            {
                if (++count > 2000 || item is null || !Enum.IsDefined(item.Kind) || string.IsNullOrWhiteSpace(item.Id) || !ids.Add(item.Id)) throw new FormatException("Itens inválidos, repetidos ou acima do limite de 2.000.");
                if (string.IsNullOrWhiteSpace(item.Title) || new[] { item.Title, item.Detail, item.Observation, item.LibraryId, item.SongName }.Any(x => x is { Length: > 2048 }) || item.Detail is null || item.Observation is null || item.SongId is <= 0) throw new FormatException("Confira título, texto e vínculos do item (até 2.048 caracteres por campo).");
                var p = item.Preset;
                if (p is null || p.Minutes is < 1 or > 1440 || p.Volume is < 0 or > 100 || p.AnimationSeconds is < 1 or > 120 || !TimeOnly.TryParseExact(p.TargetTime, "HH:mm", out _) || !new[] { "hh:mm", "hh:mm:ss", "hh:mm:ss.zzz", "nn:ss", "nn:ss.zzz" }.Contains(p.Format)) throw new FormatException("Configuração da ferramenta inválida.");
            }
        }
    }

    public static JaLiturgy Put(JaLiturgy source, string dayName, LiturgyItem item, string? afterId = null)
    {
        var days = source.Days.Select(d => d with { Items = new(d.Items) }).ToList();
        var day = days.FirstOrDefault(d => d.Name == dayName);
        if (day is null) { day = new(dayName, []); days.Add(day); days.Sort((a,b) => Array.IndexOf(DayNames,a.Name).CompareTo(Array.IndexOf(DayNames,b.Name))); }
        var index = day.Items.FindIndex(x => x.Id == item.Id);
        if (index >= 0) day.Items[index] = item;
        else { var after = day.Items.FindIndex(x => x.Id == afterId); day.Items.Insert(after >= 0 ? after + 1 : day.Items.Count, item); }
        var result = source with { Days = days }; Validate(result); return result;
    }

    public static JaLiturgy RemoveOrMove(JaLiturgy source, string id, int? offset)
    {
        var days = source.Days.Select(d => d with { Items = new(d.Items) }).ToList();
        foreach (var day in days)
        {
            var index = day.Items.FindIndex(x => x.Id == id);
            if (index < 0) continue;
            if (offset is null) day.Items.RemoveAt(index);
            else { var target = index + offset.Value; if (target >= 0 && target < day.Items.Count) (day.Items[index],day.Items[target]) = (day.Items[target],day.Items[index]); }
            break;
        }
        var result = source with { Days = days }; Validate(result); return result;
    }
}
