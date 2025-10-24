namespace App_prueba_10.Services.Interfaces;

public interface INavigationServiceBook
{
    Task NavigateToAsync<TViewModel>(object? parameter= null);
    Task GoBackAsync();
}