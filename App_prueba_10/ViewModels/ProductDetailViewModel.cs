using App_prueba_10.Models;
using App_prueba_10.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

namespace App_prueba_10.ViewModels;

public partial class ProductDetailViewModel:ObservableObject,IInitialize
{
    [ObservableProperty]
    private Product product;

    public void Initialize(object parameter)
    {
        if (parameter is Product p)
            Product = p;
    }
}