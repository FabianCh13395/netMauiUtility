using App_prueba_10.Pages.Controls;
using App_prueba_10.Services.Interfaces;

namespace App_prueba_10.Services;

public class LoadingService:ILoadingService
{
    private LoadingOverlay? _overlay;
    private LoadingOverlay? GetOverlay()
    {
        if (_overlay == null && Application.Current is App app)
            _overlay = app.GetGlobalOverlay();

        return _overlay;
    }


    // public LoadingService()
    // {
    //     MainThread.BeginInvokeOnMainThread(() =>
    //     {
    //         _overlay = new LoadingOverlay();
    //         var mainPage = Application.Current.Windows[0].Page;
    //         if (mainPage is NavigationPage navPage && navPage.CurrentPage != null)
    //         {
    //             (navPage.CurrentPage as ContentPage)?.Content.FindByName<Grid>("MainLayout")?.Children.Add(_overlay);
    //         }
    //     });
    // }

    public async Task MostrarAsync(string mensaje = "Espere.....")
    {
        var overlay = GetOverlay();
        if (overlay == null) return;

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await overlay.MostrarAsync(mensaje);
        });
    }

    public async Task OcultarAsync()
    {
        var overlay = GetOverlay();
        if (overlay == null) return;

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await overlay.OcultarAsync();
        });
    }
    // private void AddOverlayToPage(Page page, LoadingOverlay overlay)
    // {
    //     if (page is not ContentPage contentPage) return;
    //     if (contentPage.Content is Layout layout)
    //     {
    //         layout.Children.Add(overlay);
    //     }
    //     else
    //     {
    //         // Si el contenido no es un Layout, lo envolvemos en un Grid
    //         var grid = new Grid();
    //         var original = contentPage.Content;
    //         contentPage.Content = null;
    //
    //         grid.Children.Add(original);
    //         grid.Children.Add(overlay);
    //         contentPage.Content = grid;
    //     }
    // }
}