using App_prueba_10.Pages;
using App_prueba_10.Pages.Controls;
using Microsoft.Maui.Layouts;


namespace App_prueba_10;

public partial class App : Application
{
   
    public App()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(InitPage),typeof(InitPage));
        Routing.RegisterRoute(nameof(ProductListPage), typeof(ProductListPage));
        
    }
    
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}