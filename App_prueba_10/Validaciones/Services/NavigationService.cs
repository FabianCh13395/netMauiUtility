namespace App_prueba_10.Validaciones;

public class NavigationService:INavigationService
{
    public async Task NavigateToAsync(Page page)
    {
        var window = Application.Current?.Windows.FirstOrDefault();
        if (window?.Page is NavigationPage navPage)
        {
            await navPage.PushAsync(page);
        }
        else if (window != null)
        {
            // Si no hay NavigationPage, la creamos
            window.Page = new NavigationPage(page);
        }
    }

    public async Task GoBackAsync()
    {
        var window = Application.Current?.Windows.FirstOrDefault();
        if (window?.Page is NavigationPage navPage)
        {
            if (navPage.Navigation.NavigationStack.Count > 1)
                await navPage.PopAsync();
        }
    }
}