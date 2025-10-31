namespace App_prueba_10.Services.Interfaces;

public interface ILoadingService
{
    void MostrarAsync(string mensaje = "Espere.....");
    void OcultarAsync();

    /// Actualiza el mensaje del loading mientras está visible
    void UpdateMessage(string message, string subMessage = "");
    
    /// Ejecuta una acción mostrando el loading automáticamente
    Task ExecuteWithLoadingAsync(Func<Task> action, string message = "Procesando...", string subMessage = "");
    
    /// Ejecuta una función con retorno mostrando el loading automáticamente
    Task<T> ExecuteWithLoadingAsync<T>(Func<Task<T>> action, string message = "Procesando...", string subMessage = "");
    

}