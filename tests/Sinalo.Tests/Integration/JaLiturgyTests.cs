using System.IO;
using Sinalo.Application.Liturgy;
using Sinalo.Infrastructure;

namespace Sinalo.Tests.Integration;

public sealed class JaLiturgyTests
{
    [Fact]
    public void LegacyOrderAndFluteDayNames_PreserveReferencesWithoutBinding()
    {
        var result = JaLiturgyParser.Parse("""
            [Geral]
            7=two;missing;one;
            Domingo=three
            [one]
            tipo=musica
            item=Hino inicial
            musica=123
            [two]
            tipo=arquivo
            item=Vídeo
            dir=\\outro-pc\video.mp4
            [three]
            tipo=arquivo
            item=Slides
            dir=C:\sermao.pptx
            """);
        Assert.Equal(["Domingo", "Sábado"], result.Days.Select(day => day.Name));
        Assert.Equal([LiturgyKind.Video, LiturgyKind.Other, LiturgyKind.Song], result.Days[1].Items.Select(item => item.Kind));
        Assert.Equal(LiturgyKind.Other, result.Days[0].Items[0].Kind);
        Assert.All(result.Days.SelectMany(day => day.Items), item => { Assert.Null(item.LibraryId); Assert.Null(item.SongId); });
    }

    [Theory]
    [InlineData("not an ini")]
    [InlineData("[Geral]\n7=\n")]
    [InlineData("[Geral]\n[Geral]")]
    public void RejectsInvalidInput(string text) => Assert.Throws<FormatException>(() => JaLiturgyParser.Parse(text));

    [Fact]
    public async Task SavedBindingsAndOrderSurviveReload()
    {
        var root = Directory.CreateTempSubdirectory("sinalo-ja-");
        try
        {
            var store = new LocalLiturgyExperimentStore(Path.Combine(root.FullName, "local.json"));
            Assert.Null(await store.LoadAsync());
            await store.SaveAsync(new([new("Sábado", [new("Vídeo", "", LiturgyKind.Video, "video-1"), new("Hino", "", LiturgyKind.Song, SongId: 4)])]));
            var day = Assert.Single((await store.LoadAsync())!.Days);
            Assert.Equal("video-1", day.Items[0].LibraryId);
            Assert.Equal(4, day.Items[1].SongId);
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public async Task OptionalLocalSample_IsReadOnly()
    {
        var path = Environment.GetEnvironmentVariable("SINALO_LITURGY_TEST_SAMPLE");
        if (string.IsNullOrEmpty(path)) return;
        var result = await LocalLiturgyExperimentStore.ImportAsync(path);
        Assert.Equal(7, result.Days.Count);
        Assert.Contains(result.Days.Single(day => day.Name == "Sábado").Items, item => item.Kind == LiturgyKind.Song);
        Assert.All(result.Days.SelectMany(day => day.Items), item => { Assert.Null(item.LibraryId); Assert.Null(item.SongId); });
    }
}
