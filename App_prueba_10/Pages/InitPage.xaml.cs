
using App_prueba_10.ViewModels;

namespace App_prueba_10.Pages;

public partial class InitPage : ContentPage
{
    public InitPage(InitPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        
    }

}