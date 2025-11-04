using CommunityToolkit.Mvvm.ComponentModel;
using Lab_2_layout.Services;
using Lab_2_layout.ViewModels;
using Lab_2_layout.Views;
using Microsoft.Extensions.Logging;

namespace Lab_2_layout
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

            // --- ADD THIS SECTION ---

            // Register Services
            builder.Services.AddSingleton<INavigationService, NavigationService>();

            // Register Views and ViewModels
            // Singleton: Only one instance exists for the app
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();

            // Transient: A new instance is created every time it's requested
            builder.Services.AddTransient<PetListingsPage>();
            builder.Services.AddTransient<PetListingsViewModel>();

            builder.Services.AddTransient<PetDetailsPage>();
            builder.Services.AddTransient<PetDetailsViewModel>();

            // --- END OF NEW SECTION ---

            return builder.Build();
        }
    }
}