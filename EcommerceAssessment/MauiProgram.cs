using EcommerceAssessment.Services;
using EcommerceAssessment.ViewModels;
using EcommerceAssessment.Views;
using Microsoft.Extensions.Logging;

namespace EcommerceAssessment
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Registers HttpClient factory and injects it into ApiService
            builder.Services.AddHttpClient<IApiService, ApiService>();
            builder.Services.AddSingleton<ICartService, CartService>();

            builder.Services.AddTransient<CatalogPage>();
            builder.Services.AddTransient<CatalogViewModel>();

            builder.Services.AddTransient<CartPage>();
            builder.Services.AddTransient<CartViewModel>();

            Routing.RegisterRoute(nameof(CartPage), typeof(CartPage));


            return builder.Build();
        }
    }
}
