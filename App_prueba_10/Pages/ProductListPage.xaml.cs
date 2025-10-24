using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_prueba_10.ViewModels;

namespace App_prueba_10.Pages;

public partial class ProductListPage : ContentPage
{
    private readonly ProductListViewModel _viewModel;
    public ProductListPage(ProductListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel=viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargaProductosAsync();
    }
}