

namespace App_prueba_10.Pages.Controls;

public partial class LoadingOverlay : ContentView
{
    public LoadingOverlay()
    {
        InitializeComponent();
        
    }


    public void MostrarAsync(string mensaje)
    {
        TxtMessage.Text = mensaje;
        IsVisible = true;
        AnimateShow();
    }
    public void  OcultarAsync()
    {
        AnimateHide();
    }
    
    public void UpdateMessage(string message)
    {
        try
        {
            // Actualizar mensaje principal
            if (!string.IsNullOrEmpty(message))
            {
                TxtMessage.Text = message;
            }
            
            // Actualizar submensaje
            // if (!string.IsNullOrEmpty(subMessage))
            // {
            //     SubMessageLabel.Text = subMessage;
            //     SubMessageLabel.IsVisible = true;
            //     SubMessage = subMessage;
            // }
            // else
            // {
            //     SubMessageLabel.IsVisible = false;
            //     SubMessage = string.Empty;
            // }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadingOverlay Error en UpdateMessage: {ex.Message}");
        }
    }
    
    private async void AnimateShow()
    {
        try
        {
            // Iniciar con opacidad 0
            Opacity = 0;
            
            // Animar fade in
            await this.FadeTo(1, 250, Easing.CubicIn);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadingOverlay Error en AnimateShow: {ex.Message}");
            Opacity = 1; // Asegurar que sea visible
        }
    }

    private async void AnimateHide()
    {
        try
        {
            // Animar fade out
            await this.FadeTo(0, 200, Easing.CubicOut);
            
            // Ocultar después de la animación
            IsVisible = false;
            
            // Restaurar opacidad para la próxima vez
            Opacity = 1;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadingOverlay Error en AnimateHide: {ex.Message}");
            IsVisible = false;
            Opacity = 1;
        }
    }
}