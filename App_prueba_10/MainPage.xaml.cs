using App_prueba_10.ViewModels;
using Microsoft.Maui.Controls;

namespace App_prueba_10;

public partial class MainPage : ContentPage
{
   

    public MainPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    
}