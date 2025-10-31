using App_prueba_10.Pages;
using App_prueba_10.Services;
using App_prueba_10.Services.Interfaces;
using App_prueba_10.Validaciones;
using App_prueba_10.ViewModels;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using IPopupService = App_prueba_10.Services.Interfaces.IPopupService;


namespace App_prueba_10;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        builder.Services.AddTransient<ProductListViewModel>().AddTransient<ProductListPage>();
        builder.Services.AddTransient<LoginViewModelTwo>().AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>().AddTransient<MainPage>();
        builder.Services.AddTransient<InitPageViewModel>().AddTransient<InitPage>();
        builder.Services.AddTransient<ProductDetailViewModel>().AddTransient<ProductDetailPage>();
        builder.Services.AddHttpClient<IProductService, ProductService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<INavigationServiceBook, NavigationServiceBook>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<ILoadingService, LoadingService>();
        builder.Services.AddTransient<IPopupService, PopupService>();
        return builder.Build();
    }
}