using System.IO;
using System.Windows;
using Sinalo.Application.Liturgy;
using Sinalo.Application.LouvorJa;
using Sinalo.Domain;
using Sinalo.Infrastructure;

namespace Sinalo.App;

public partial class LiturgyExperimentWindow : Window
{
    private readonly MainWindow _main;
    private readonly LocalLiturgyExperimentStore _store;
    private JaLiturgy? _liturgy;
    private bool _busy;

    public LiturgyExperimentWindow(MainWindow main)
    {
        _main = main; Owner = main;
        _store = new(Path.Combine(new LocalSinaloPathService().GetPaths().DataPath, "liturgia-experimento.json"));
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            MaxHeight = SystemParameters.WorkArea.Height;
            await RunAsync(async () =>
            {
                _liturgy = await Task.Run(_store.LoadAsync);
                Refresh();
                Status.Text = _liturgy is null ? "Selecione Importar .ja para começar." : "Liturgia local restaurada.";
            });
        };
        Closing += (_, args) => args.Cancel = _busy;
    }

    private async Task RunAsync(Func<Task> action)
    {
        if (_busy) return;
        _busy = true;
        if (Content is UIElement panel) panel.IsEnabled = false;
        try { await action(); }
        catch (Exception error) { Status.Text = "Não foi possível concluir: " + error.Message; }
        finally
        {
            _busy = false;
            if (Content is UIElement current) current.IsEnabled = true;
        }
    }

    private void Refresh(int day = 0, int item = 0)
    {
        Days.ItemsSource = _liturgy?.Days;
        Days.SelectedIndex = day;
        Items.SelectedIndex = item;
    }

    private void Day_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        Items.ItemsSource = (Days.SelectedItem as LiturgyDay)?.Items;
        Items.SelectedIndex = 0;
        UpdateSelection();
    }

    private void Item_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => UpdateSelection();

    private void UpdateSelection()
    {
        if (SelectionStatus is null) return;
        var item = Items.SelectedItem as LiturgyItem;
        VideoTools.Visibility = item?.Kind == LiturgyKind.Video ? Visibility.Visible : Visibility.Collapsed;
        SongTools.Visibility = item?.Kind == LiturgyKind.Song ? Visibility.Visible : Visibility.Collapsed;
        Songs.ItemsSource = null;
        Query.Text = item?.Kind == LiturgyKind.Song ? item.Detail : "";
        Up.IsEnabled = Items.SelectedIndex > 0;
        Down.IsEnabled = Items.SelectedIndex >= 0 && Items.SelectedIndex + 1 < Items.Items.Count;
        Play.IsEnabled = item?.LibraryId is not null || item?.SongId is not null;
        SelectionStatus.Text = item switch
        {
            { LibraryId: not null } => "Vídeo vinculado à Biblioteca. O arquivo será validado ao reproduzir.",
            { SongId: not null } => "Música vinculada no Flute: " + item.SongName,
            { Kind: LiturgyKind.Video } => "Pendente: vincule um vídeo já cadastrado na Biblioteca.",
            { Kind: LiturgyKind.Song } => "Pendente: busque e confirme a música no Flute.",
            { Kind: LiturgyKind.Note } => "Nota ou separador. Não inicia reprodução.",
            { Kind: LiturgyKind.Other } => "Mantido como referência; este tipo não é reproduzido neste teste.",
            _ => "Nenhum item selecionado."
        };
    }

    private async void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Liturgia Louvor JA (*.ja)|*.ja", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true) return;
        await RunAsync(async () =>
        {
            var imported = await Task.Run(() => LocalLiturgyExperimentStore.ImportAsync(dialog.FileName));
            if (_liturgy is not null && !UiDialog.Confirm(this, "Substituir roteiro de teste?",
                "Isso substitui apenas a liturgia local de teste e seus vínculos. O arquivo .ja, a Biblioteca e o Flute não serão modificados.", "Substituir")) return;
            await Task.Run(() => _store.SaveAsync(imported));
            _liturgy = imported; Refresh();
            Status.Text = $"Importados {imported.Days.Sum(day => day.Items.Count)} itens em {imported.Days.Count} dias. Revise os vínculos antes de reproduzir.";
        });
    }

    private Task ChangeAsync(Func<List<LiturgyItem>, int, int> change) => RunAsync(async () =>
    {
        var day = Days.SelectedIndex;
        var index = Items.SelectedIndex;
        if (_liturgy is null || day < 0 || index < 0) return;
        var copy = new JaLiturgy(_liturgy.Days.Select(value => new LiturgyDay(value.Name, [..value.Items])).ToList());
        var selection = change(copy.Days[day].Items, index);
        await Task.Run(() => _store.SaveAsync(copy));
        _liturgy = copy; Refresh(day, selection);
        Status.Text = "Alteração salva na liturgia de teste.";
    });

    private async void Up_Click(object sender, RoutedEventArgs e) => await MoveAsync(-1);
    private async void Down_Click(object sender, RoutedEventArgs e) => await MoveAsync(1);
    private Task MoveAsync(int offset) => ChangeAsync((items, index) =>
    {
        var target = index + offset;
        if (target < 0 || target >= items.Count) return index;
        (items[index], items[target]) = (items[target], items[index]);
        return target;
    });

    private async void LoadLibrary_Click(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (_main.Library is null) { Status.Text = "Biblioteca indisponível."; return; }
        Videos.ItemsSource = (await _main.Library.AllMediaAsync()).Where(item => item.CanPlay).ToList();
        Status.Text = "Escolha um vídeo da Biblioteca e clique em Vincular vídeo.";
    });

    private async void BindVideo_Click(object sender, RoutedEventArgs e)
    {
        if (Videos.SelectedItem is not LibraryMedia video || Items.SelectedItem is not LiturgyItem { Kind: LiturgyKind.Video }) return;
        await ChangeAsync((items, index) => { items[index] = items[index] with { LibraryId = video.Id }; return index; });
    }

    private async void SearchSong_Click(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        Songs.ItemsSource = null;
        if (_main.LiturgyFlute is not { CanEditSearch: true } flute)
        { Status.Text = "Conecte o Louvor JA Flute no painel de integração e tente novamente."; return; }
        if (string.IsNullOrWhiteSpace(Query.Text)) { Status.Text = "Informe o título ou número da música."; return; }
        flute.Query = Query.Text.Trim();
        await flute.SearchCommand.ExecuteAsync(null);
        Songs.ItemsSource = flute.Songs.ToList();
        Status.Text = flute.SearchStatus;
    });

    private async void BindSong_Click(object sender, RoutedEventArgs e)
    {
        if (Songs.SelectedItem is not LouvorJaSong song || Items.SelectedItem is not LiturgyItem { Kind: LiturgyKind.Song }) return;
        await ChangeAsync((items, index) => { items[index] = items[index] with { SongId = song.Id, SongName = song.Name }; return index; });
    }

    private async void Play_Click(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (Items.SelectedItem is not LiturgyItem item) return;
        if (item is { Kind: LiturgyKind.Video, LibraryId: { } video })
            Status.Text = await _main.PlayLiturgyVideoAsync(video);
        else if (item is { Kind: LiturgyKind.Song, SongId: { } id, SongName: { } title })
        {
            if (_main.LiturgyFlute is not { CanEditSearch: true, IsSearching: false } flute)
            { Status.Text = "Conecte o Flute e aguarde as operações pendentes antes de reproduzir."; return; }
            await flute.OpenSongAsync(new(id, title, "", false), LouvorJaMode.Sung);
            Status.Text = flute.Message;
        }
    });

    private async void StopSong_Click(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (_main.LiturgyFlute is not { CanRefresh: true } flute)
        { Status.Text = "Conecte o Flute ou aguarde o comando em andamento."; return; }
        await flute.RefreshCommand.ExecuteAsync(null);
        if (!flute.CloseCommand.CanExecute(null)) { Status.Text = "Nenhuma mídia ativa disponível para encerrar no Flute."; return; }
        await flute.CloseCommand.ExecuteAsync(null);
        Status.Text = flute.Message;
    });

    private async void StopVideo_Click(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (_main.Playback is not { } player || !player.StopCommand.CanExecute(null))
        { Status.Text = "O vídeo não está ativo ou precisa ser encerrado no player externo."; return; }
        await player.StopCommand.ExecuteAsync(null);
        Status.Text = player.Snapshot.IsActive ? "O vídeo ainda está ativo. Confira o player." : "Vídeo encerrado.";
    });
}
