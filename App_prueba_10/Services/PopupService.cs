using App_prueba_10.Services.Interfaces;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace App_prueba_10.Services;

public class PopupService:IPopupService
{
    Page page {get;set;}
    public void Init(Page page)
    {
        this.page = page;
    }

    public void ClosePopup(Popup popup)
    {
        // if (page == null)
        // {
        //     var window=Application.Current?.Windows?.FirstOrDefault();
        //     page=window?.Page;
        // }
        var currentPage = GetCurrentPage();

        popup.CloseAsync();

    }

    public void ShowPopup(Popup popup)
    {
        // if (page == null)
        // {
        //     var window=Application.Current?.Windows?.FirstOrDefault();
        //     page=window?.Page;
        // }
        var currentPage = GetCurrentPage();
        currentPage.ShowPopup(popup);
    }
    
    private Page GetCurrentPage()
    {
        if (page != null)
            return page;

        // Para AppShell, usa Shell.Current.CurrentPage
        if (Shell.Current?.CurrentPage != null)
            return Shell.Current.CurrentPage;

        // Fallback: buscar en la navegación del Shell
        var navPage = Shell.Current?.Navigation?.NavigationStack?.LastOrDefault();
        if (navPage != null)
            return navPage;

        // Último recurso
        var window = Application.Current?.Windows?.FirstOrDefault();
        return window?.Page;
    }
}