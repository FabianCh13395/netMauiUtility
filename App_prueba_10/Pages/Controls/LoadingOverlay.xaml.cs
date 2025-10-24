

namespace App_prueba_10.Pages.Controls;

public partial class LoadingOverlay : ContentView
{
    public LoadingOverlay()
    {
        InitializeComponent();
    }


    public async Task MostrarAsync(string mensaje)
    {
        txtMessage.Text = mensaje;
        IsVisible = true;
        await this.FadeToAsync(1, 250, Easing.CubicIn);
    }
    public async Task OcultarAsync()
    {
        await this.FadeToAsync(0, 150, Easing.CubicOut);
        IsVisible = false;
    }
}