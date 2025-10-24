using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

namespace App_prueba_10.ViewModels;

public partial class InitPageViewModel:ObservableObject
{
    [ObservableProperty]
    string received ;

    public InitPageViewModel()
    {
        WeakReferenceMessenger.Default.Register<string>(this, (r, m) =>
        {
            Received = m;
            Debug.WriteLine($"Mensaje recibido: {received}");
        });
    }
}