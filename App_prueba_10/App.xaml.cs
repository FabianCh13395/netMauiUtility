using App_prueba_10.Pages;
using App_prueba_10.Pages.Controls;
using Microsoft.Maui.Layouts;


namespace App_prueba_10;

public partial class App : Application
{
    private readonly LoadingOverlay _overlay;
    private readonly AbsoluteLayout _layout;
    public App()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(InitPage),typeof(InitPage));
        
        // Crear overlay global
        var shell = new AppShell();
        _overlay = new LoadingOverlay();

        // ✅ AbsoluteLayout como contenedor visual principal
        _layout = new AbsoluteLayout();

        // Agregamos el Shell
        AbsoluteLayout.SetLayoutFlags(shell, AbsoluteLayoutFlags.All);
        AbsoluteLayout.SetLayoutBounds(shell, new Rect(0, 0, 1, 1));
        _layout.Children.Add(shell);

        // Agregamos el Overlay encima del Shell
        AbsoluteLayout.SetLayoutFlags(_overlay, AbsoluteLayoutFlags.All);
        AbsoluteLayout.SetLayoutBounds(_overlay, new Rect(0, 0, 1, 1));
        _layout.Children.Add(_overlay);

        // ✅ Crear una ContentPage envolvente (solo contenedor)
        MainPage = new ContentPage
        {
            Content = _layout
        };
    }
    public LoadingOverlay GetGlobalOverlay() => _overlay;

    // protected override Window CreateWindow(IActivationState? activationState)
    // {
    //     return new Window(new AppShell());
    // }
}