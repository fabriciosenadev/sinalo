using Sinalo.App.ViewModels;
namespace Sinalo.App;
public partial class MainWindow
{
    private LinkedVideoInspectionCoordinator? _linkedVideoInspection;
    private bool _linkedVideoInspectionClosed;
    private void InitializeLinkedVideoInspection()
    {
        Loaded += (_, _) => BindLinkedVideoInspection();
        DataContextChanged += (_, _) => { if (IsLoaded) BindLinkedVideoInspection(); };
        Closed += (_, _) => { _linkedVideoInspectionClosed = true; _linkedVideoInspection?.Dispose(); };
    }
    private void BindLinkedVideoInspection()
    {
        _linkedVideoInspection?.Dispose(); _linkedVideoInspection = null;
        if (!_linkedVideoInspectionClosed && LinkedVideoService is not null && DataContext is HomeViewModel home)
        {
            _linkedVideoInspection = new(home, LinkedVideoService);
            _linkedVideoInspection.Schedule();
        }
    }
}
