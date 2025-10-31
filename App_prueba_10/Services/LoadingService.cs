using App_prueba_10.Pages.Controls;
using App_prueba_10.Services.Interfaces;

namespace App_prueba_10.Services;

public class LoadingService:ILoadingService
{
    private LoadingOverlay _overlayActual;
    private Page? _pageActual;
    
    public void MostrarAsync(string mensaje = "Espere.....")
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                _pageActual = GetCurrentPage();
                
                if (_pageActual == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadingService: No se pudo obtener la página actual");
                    return;
                }

                // Buscar el LoadingOverlay en la página actual
                _overlayActual = FindLoadingOverlay(_pageActual);

                if (_overlayActual == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadingService: No se encontró LoadingOverlay en la página");
                    return;
                }

                 _overlayActual.MostrarAsync(mensaje);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadingService Error en Show: {ex.Message}");
            }
        });
    }

    public void OcultarAsync()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                _overlayActual?.OcultarAsync();
                _overlayActual = null;
                _pageActual = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadingService Error en Hide: {ex.Message}");
            }
        });
    }

    public void UpdateMessage(string message, string subMessage = "")
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                _overlayActual?.UpdateMessage(message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadingService Error en UpdateMessage: {ex.Message}");
            }
        });
    }

    public async Task ExecuteWithLoadingAsync(Func<Task> action, string message = "Procesando...", string subMessage = "")
    {
        try
        {
            MostrarAsync(message);
            await action();
        }
        catch
        {
            throw; // Re-lanzar la excepción para que el llamador pueda manejarla
        }
        finally
        {
            OcultarAsync();
        }
    }

    public async Task<T> ExecuteWithLoadingAsync<T>(Func<Task<T>> action, string message = "Procesando...", string subMessage = "")
    {
        try
        {
            MostrarAsync(message);
            return await action();
        }
        catch
        {
            throw; // Re-lanzar la excepción para que el llamador pueda manejarla
        }
        finally
        {
            OcultarAsync();
        }
    }
    
    // ========================================
    // MÉTODOS PRIVADOS AUXILIARES
    // ========================================

    private Page? GetCurrentPage()
    {
        var mainPage = Application.Current?.Windows[0].Page;
        
        if (mainPage is Shell shell)
        {
            return shell.CurrentPage;
        }

        if (mainPage is NavigationPage navigationPage)
        {
            return navigationPage.CurrentPage;
        }

        if (mainPage is TabbedPage tabbedPage)
        {
            return tabbedPage.CurrentPage;
        }

        if (mainPage is FlyoutPage flyoutPage)
        {
            return flyoutPage.Detail;
        }

        return mainPage;
    }
    private LoadingOverlay? FindLoadingOverlay(Element element)
    {
        // Caso 1: Shell (AppShell)
        if (element is Shell shell && shell.CurrentPage != null)
        {
            return FindLoadingOverlay(shell.CurrentPage);
        }
        if (element is ContentPage contentPage && contentPage.Content != null)
        {
            return FindLoadingOverlayInView(contentPage.Content);
        }
        
        if (element is NavigationPage navPage && navPage.CurrentPage != null)
        {
            return FindLoadingOverlay(navPage.CurrentPage);
        }

        if (element is TabbedPage tabbedPage && tabbedPage.CurrentPage != null)
        {
            return FindLoadingOverlay(tabbedPage.CurrentPage);
        }

        if (element is FlyoutPage flyoutPage && flyoutPage.Detail != null)
        {
            return FindLoadingOverlay(flyoutPage.Detail);
        }

        return null;
    }
    private LoadingOverlay? FindLoadingOverlayInView(View view)
    {
        // Si el view es directamente un LoadingOverlay, retornarlo
        if (view is LoadingOverlay overlay)
            return overlay;

        // Buscar en Grid (el contenedor más común)
        if (view is Grid grid)
        {
            foreach (var child in grid.Children)
            {
                if (child is LoadingOverlay gridOverlay)
                    return gridOverlay;
                
                if (child is View childView)
                {
                    var found = FindLoadingOverlayInView(childView);
                    if (found != null)
                        return found;
                }
            }
        }

        // Buscar en ContentView
        if (view is ContentView contentView && contentView.Content != null)
        {
            return FindLoadingOverlayInView(contentView.Content);
        }

        // Buscar en VerticalStackLayout
        if (view is VerticalStackLayout verticalStack)
        {
            foreach (var child in verticalStack.Children)
            {
                if (child is LoadingOverlay stackOverlay)
                    return stackOverlay;
                
                if (child is View childView)
                {
                    var found = FindLoadingOverlayInView(childView);
                    if (found != null)
                        return found;
                }
            }
        }

        // Buscar en HorizontalStackLayout
        if (view is HorizontalStackLayout horizontalStack)
        {
            foreach (var child in horizontalStack.Children)
            {
                if (child is LoadingOverlay stackOverlay)
                    return stackOverlay;
                
                if (child is View childView)
                {
                    var found = FindLoadingOverlayInView(childView);
                    if (found != null)
                        return found;
                }
            }
        }

        // Buscar en AbsoluteLayout
        if (view is AbsoluteLayout absoluteLayout)
        {
            foreach (var child in absoluteLayout.Children)
            {
                if (child is LoadingOverlay absOverlay)
                    return absOverlay;
                
                if (child is View childView)
                {
                    var found = FindLoadingOverlayInView(childView);
                    if (found != null)
                        return found;
                }
            }
        }

        return null;
    }
}