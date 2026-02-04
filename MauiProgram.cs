using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SignInWorkout.Service;
using SignInWorkout.ViewModels;

namespace SignInWorkout
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
            // Initialize the .NET MAUI Community Toolkit by adding the below line of code
            .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");

                    //fonts.AddFont("MaterialSymbols1.ttf", "MaterialSymbolsFont");
                });


            #region Dependency Injection for Views, ViewModels and Services
            builder.RegisterViews().RegisterViewModels().RegisterServices();
            #endregion


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
        public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
        {
            //Register ViewModels for Dependency Injection
            builder.Services.AddTransient<Views.SignInPage>();
            builder.Services.AddTransient<Views.SignUpPage>();
            builder.Services.AddTransient<Views.UserDetailsPage>();
            builder.Services.AddTransient<Views.AdminPage>();
            builder.Services.AddTransient<Views.UsersListPage>();
            return builder;
        }
        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<SignInWorkout.ViewModels.SignInViewModel>();
            builder.Services.AddTransient<SignInWorkout.ViewModels.MainPageViewModel>();
            builder.Services.AddTransient<SignInWorkout.ViewModels.AdminPageViewModel>();
            builder.Services.AddTransient<SignInWorkout.ViewModels.UsersListViewModel>();
            builder.Services.AddTransient<SignInWorkout.ViewModels.UserDetailsPageViewModel>(); 
            builder.Services.AddSingleton<AppShellViewModel>();
            return builder;
        }
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)  
        {
            builder.Services.AddSingleton<IDBService, DBMockup>();
            builder.Services.AddSingleton<DBMockup>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<SignUpViewModel>();
            builder.Services.AddSingleton<Views.SignUpPage>();
            return builder;
        }
    }
}
