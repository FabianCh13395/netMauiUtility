namespace App_prueba_10.Services.Interfaces;

public interface ILoadingService
{
    Task MostrarAsync(string mensaje = "Espere.....");
    Task OcultarAsync();
}