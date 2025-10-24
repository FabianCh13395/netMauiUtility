namespace App_prueba_10.Services.Interfaces;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password);
}