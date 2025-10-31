using System.Collections.ObjectModel;
using App_prueba_10.Models;
using App_prueba_10.Pages.Controls;
using App_prueba_10.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App_prueba_10.ViewModels;

public partial class ProductListViewModel:ObservableObject
{
    private readonly IProductService _productService;
    private readonly INavigationServiceBook _serviceBook;
    private readonly IPopupService _loadingService;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    public ProductListViewModel(IProductService productService, INavigationServiceBook serviceBook, IPopupService loadingService)
    {
        _productService = productService;
        _serviceBook = serviceBook;
        _loadingService = loadingService;
        
    }
    
    [RelayCommand]
    public async Task CargaProductosAsync()
    {
        var loading = new PopLoading();
        if(IsBusy) return;
        _loadingService.ShowPopup(loading);
        try
        {
            IsBusy = true;
            var items = await _productService.GetProductAsync();
            Products = new ObservableCollection<Product>(items);
        }
        catch (Exception e)  
        {
            await Application.Current.Windows[0].Page.DisplayAlertAsync("Error", e.Message, "Ok");
            
        }
        finally
        {
            _loadingService.ClosePopup(loading);
            IsBusy=false;
        }
    }
    
    [RelayCommand]
    public async Task GoToDetailAsync(Product? selectedProduct)
    {
        if (selectedProduct == null)
        {
            return;
        }
        await _serviceBook.NavigateToAsync<ProductDetailViewModel>(selectedProduct);
    }
}