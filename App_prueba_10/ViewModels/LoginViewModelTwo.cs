using App_prueba_10.Pages;
using App_prueba_10.Pages.Controls;
using App_prueba_10.Services.Interfaces;
using App_prueba_10.Validaciones;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App_prueba_10.ViewModels;

public partial class LoginViewModelTwo:ObservableObject
{
    private readonly INavigationServiceBook _navigationServiceBook;
    private readonly IAuthService _authService;
    private readonly IPopupService _loadingService;

    [ObservableProperty]
    private ValidacionObjeto<string> email = new();
    [ObservableProperty]
    private ValidacionObjeto<string> password = new();
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string errorMessage;

    public LoginViewModelTwo(INavigationServiceBook navigationServiceBook,IAuthService authService,IPopupService loadingService)
    {
        _navigationServiceBook = navigationServiceBook;
        _authService = authService;
        _loadingService = loadingService;
        
        
        // Configuramos las reglas de validación
        Email.Validations.Add(new ValidarCampoVacio<string>() { ValidationMessage = "El correo es obligatorio." });
        Email.Validations.Add(new EmailRule<string> { ValidationMessage = "Formato de correo inválido." });

        Password.Validations.Add(new ValidarCampoVacio<string>() { ValidationMessage = "La contraseña es obligatoria." });
        Password.Validations.Add(new PasswordRule<string> { ValidationMessage = "Debe tener 8 caracteres, 1 mayúscula, 1 número y 1 símbolo." });
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        var loading = new PopLoading();
        if(IsBusy) return;
        IsBusy = true;
        ErrorMessage=string.Empty;
        try
        {
            
            _loadingService.ShowPopup(loading);
            bool isEmailValid = Email.Validate();
            bool isPasswordValid = Password.Validate();

            if (!isEmailValid || !isPasswordValid)
            {
                ErrorMessage = "Por favor, corrige los errores.";
                return;
            }

            var ok = await _authService.LoginAsync(Email.Value, Password.Value);
            
            if (ok)
            {
                // await _navigationServiceBook.NavigateToAsync<ProductListViewModel>();
                await Shell.Current.GoToAsync(nameof(ProductListPage));
            }
            else
            {
                ErrorMessage = "Credenciales incorrectas.";
            }

        }
        finally
        {
            _loadingService.ClosePopup(loading);
            IsBusy=false;
        }
    }
}