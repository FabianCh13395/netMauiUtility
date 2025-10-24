namespace App_prueba_10.Validaciones;

public class DialogService:IDialogService
{
    public Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        var page = GetCurrentPage();
        if (page != null)
            return page.DisplayAlertAsync(title, message, cancel);
        return Task.CompletedTask;
    }

    public Task<bool> ShowConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No")
    {
        var page = GetCurrentPage();
        if (page != null)
            return page.DisplayAlertAsync(title, message, accept, cancel);
        return Task.FromResult(false);
    }

    private static Page? GetCurrentPage()
    {
        if (Shell.Current != null)
        {
            return Shell.Current.CurrentPage;
        }

        var window = Application.Current?.Windows?.FirstOrDefault();
        return window?.Page;
    }
}