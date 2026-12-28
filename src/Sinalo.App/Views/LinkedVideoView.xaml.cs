using System.Windows;
using System.Windows.Controls;
namespace Sinalo.App.Views;
public partial class LinkedVideoView : System.Windows.Controls.UserControl
{
 public LinkedVideoView() { InitializeComponent(); }
 private async void PlayResult_Click(object sender,RoutedEventArgs e) {if(Window.GetWindow(this) is MainWindow main&&DataContext is ViewModels.HomeViewModel {LinkedVideoResultId:{} id} home)home.LinkedVideoStatus=await main.PlayLinkedResultAsync(id);}
 private async void RevealResult_Click(object sender,RoutedEventArgs e) {if(Window.GetWindow(this) is MainWindow main&&DataContext is ViewModels.HomeViewModel {LinkedVideoResultId:{} id})await main.RevealLinkedResultAsync(id);}
 private void OpenDownloads_Click(object sender, RoutedEventArgs e) => (Window.GetWindow(this) as MainWindow)?.ShowDownloads();
 private void InspectLinkedVideo_Click(object sender, RoutedEventArgs e) => (Window.GetWindow(this) as MainWindow)?.InspectLinkedVideo_Click(sender, e);
 private void QueueLinkedVideo_Click(object sender, RoutedEventArgs e) => (Window.GetWindow(this) as MainWindow)?.QueueLinkedVideo_Click(sender, e);
}
