namespace App_prueba_10.Validaciones;

public interface INavigationService
{
    Task NavigateToAsync(Page page);
    Task GoBackAsync();
}