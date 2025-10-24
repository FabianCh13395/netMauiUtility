using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_prueba_10.ViewModels;

namespace App_prueba_10.Pages;

public partial class ProductDetailPage : ContentPage
{
    public ProductDetailPage(ProductDetailViewModel detailPage)
    {
        InitializeComponent();
        BindingContext = detailPage;
    }
}