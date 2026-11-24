using Sinalo.App.ViewModels;
namespace Sinalo.App;
public partial class MainWindow
{
    private bool _linkedResultBusy;
    internal async Task<string> PlayLinkedResultAsync(string id)
    {
        if(_linkedResultBusy)return "Aguarde a solicitação em andamento.";
        _linkedResultBusy=true;
        try {var message=await PlayLiturgyVideoAsync(id);if(DataContext is HomeViewModel home)home.OperationMessage=message;return message;}
        catch(Exception error){return "Não foi possível reproduzir: "+error.Message;}
        finally {_linkedResultBusy=false;}
    }
    internal async Task<bool> RevealLinkedResultAsync(string id)
    {
        if(_linkedResultBusy||Library is null||!await CanLeaveLibraryAsync())return false;
        _linkedResultBusy=true;
        try {if(!await Library.RevealMediaAsync(id))return false;(DataContext as HomeViewModel)?.SelectGeneralLibraryWorkspace();RefreshLibraryContext();return true;}
        catch(Exception error){Library.Message="Não foi possível localizar: "+error.Message;return false;}
        finally {_linkedResultBusy=false;}
    }
}
