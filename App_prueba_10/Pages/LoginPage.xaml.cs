using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_prueba_10.ViewModels;

namespace App_prueba_10.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModelTwo loginViewModelTwo)
    {
        InitializeComponent();
        BindingContext = loginViewModelTwo;
    }
}