using App_prueba_10.Pages;
using App_prueba_10.Services.Interfaces;
using App_prueba_10.ViewModels;

namespace App_prueba_10.Services;

public class NavigationServiceBook:INavigationServiceBook
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationServiceBook(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task NavigateToAsync<TViewModel>(object? parameter = null)
    {
        var page = GetPageForViewModel<TViewModel>();
        if (page is null)
            throw new InvalidOperationException($"No se encontró una vista para {typeof(TViewModel)}");

        if (page.BindingContext is IInitialize parameterReceiver && parameter is not null)
        {
            // ✅ Si el ViewModel implementa IInitialize, pasamos el parámetro directamente
            parameterReceiver.Initialize(parameter);
        }

        await Application.Current.Windows[0].Page.Navigation.PushAsync(page);
    }

    public async Task GoBackAsync()
    {
        await Application.Current.Windows[0].Page.Navigation.PopAsync();
    }
    
    private Page GetPageForViewModel<TViewModel>()
    {
        return typeof(TViewModel).Name switch
        {
            nameof(ProductDetailViewModel) => _serviceProvider.GetService<ProductDetailPage>(),
            nameof(ProductListViewModel) => _serviceProvider.GetService<ProductListPage>(),
            _ => throw new ArgumentException($"No se encontró vista para {typeof(TViewModel)}")
        };
    }
}