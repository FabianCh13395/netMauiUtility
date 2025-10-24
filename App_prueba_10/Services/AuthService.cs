using App_prueba_10.Services.Interfaces;

namespace App_prueba_10.Services;

public class AuthService:IAuthService
{
    public async Task<bool> LoginAsync(string email, string password)
    {
        
        await Task.Delay(5000);

        
        return email == "admin@demo.com" && password == "Admin@123";
    }
}