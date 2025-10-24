using System.Windows.Input;
using App_prueba_10.Messages;
using App_prueba_10.Pages;
using App_prueba_10.Services.Interfaces;
using App_prueba_10.Validaciones;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Controls;

namespace App_prueba_10.ViewModels;

public partial class LoginViewModel:ObservableObject
{
    public ValidacionObjeto<string> Email { get; set; } = new();
    public ValidacionObjeto<string> Password { get; set; } = new();
    
    public ValidacionObjeto<string> NombresCompletos { get;set; } = new();
    private readonly INavigationService _navigation;
    private readonly InitPageViewModel _initViewModel;
    private readonly ILoadingService _loadingService;

    public ICommand LoginCommand { get; }

    public LoginViewModel(INavigationService navigation, InitPageViewModel initViewModel, ILoadingService loadingService)
    {
        _navigation = navigation;
        _initViewModel=initViewModel;
        _loadingService = loadingService;
        // Agregar reglas
        Email.Validations.Add(new ValidarCampoVacio<string> 
            { ValidationMessage = "El correo es obligatorio." });
        Email.Validations.Add(new EmailRule<string>());

        Password.Validations.Add(new ValidarCampoVacio<string> 
            { ValidationMessage = "La contraseña es obligatoria." });
        NombresCompletos.Validations.Add(new ValidarCampoVacio<string>
            { ValidationMessage = "El nombre es un campo obligatorio" });

        LoginCommand = new Command(OnLogin);
        
    }
    private async void OnLogin()
    {
        try
        {
            var emailValid = Email.Validate();
            var passwordValid = Password.Validate();
            var nombresValid = NombresCompletos.Validate();
        

            if (!emailValid || !passwordValid || !nombresValid)
                return; // Aquí podrías mostrar menses de error en la UI

        
            // await App.Current.MainPage.DisplayAlertAsync("Éxito", "Inicio de sesión correcto", "OK");
            // Lógica de autenticación real
            // ...
            
            await _navigation.NavigateToAsync(new InitPage(_initViewModel));
            await Task.Delay(100);
            EnviarMensaje();
        }
        catch (Exception e)
        {
            throw; // TODO handle exception
        }
    }
 
    void EnviarMensaje()
    {
        string message = "Hola mundo cruel";
        WeakReferenceMessenger.Default.Send(message);
    }
}