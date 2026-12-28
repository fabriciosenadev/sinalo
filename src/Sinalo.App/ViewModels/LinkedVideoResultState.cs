using CommunityToolkit.Mvvm.ComponentModel;
namespace Sinalo.App.ViewModels;
public sealed partial class HomeViewModel
{
    [ObservableProperty] private string? linkedVideoResultId;
    [ObservableProperty] private string linkedVideoResultTitle="";
    public bool HasLinkedResult=>LinkedVideoResultId is not null;
    partial void OnLinkedVideoResultIdChanged(string? value)=>OnPropertyChanged(nameof(HasLinkedResult));
    public void SetLinkedResult(string id,string title) {LinkedVideoResultId=id;LinkedVideoResultTitle=title;}
}
