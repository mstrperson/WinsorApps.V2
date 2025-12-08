global using ErrorAction = System.Action<WinsorApps.Services.Global.Models.ErrorRecord>;
using AsyncAwaitBestPractices;
using CommunityToolkit.Maui.Core;
using Microsoft.Extensions.Logging;
using WinsorApps.MAUI.Shared;
using WinsorApps.MAUI.Shared.ViewModels;
using WinsorApps.MAUI.Shared.Athletics;
using WinsorApps.Services.Global.Services;
using WinsorApps.Services.Global;
using WinsorApps.Services.Global.Models;
using WinsorApps.Services.Athletics.Services;
using WinsorApps.MAUI.WorkoutSignIn.ViewModels;
using WinsorApps.MAUI.Shared.Athletics.ViewModels;

namespace WinsorApps.MAUI.WorkoutSignIn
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
                    fonts.AddFont("fa-regular-400.ttf", "FontAwesomeRegular");
                    fonts.AddFont("fa-solid-900.ttf", "FontAwesomeSolid");
                    fonts.AddFont("fa-brands-400.ttf", "FontAwesomeBrands");
                    fonts.AddFont("CrimsonText-Semibold.ttf", "Serif");
                    fonts.AddFont("NotoSans-Regular.ttf", "SansSerif");
                })
                .UseMauiCommunityToolkitCore()
                .AddGlobalServices()
                .AddWorkoutServices();

            builder.Services.AddSingleton<WorkoutService>();
            builder.Services.AddTransient<NewWorkoutViewModel>();
            builder.Services.AddSingleton<WorkoutListPageViewModel>();
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            var app = builder.Build();

            ServiceHelper.Initialize(app.Services);

            var logging = ServiceHelper.GetService<LocalLoggingService>();
            ServiceHelper.GetService<ApiService>().Initialize(err => logging.LogMessage(LocalLoggingService.LogLevel.Error,
                err.type, err.error)).SafeFireAndForget(e => e.LogException(logging));

            var SavedCredential = ServiceHelper.GetService<ISavedCredential>();

            if (!SavedCredential.SavedCredExists)
            {
                SavedCredential.Save("athletics.signin@winsor.edu", "#&#FYQ055zbk");
            }

            var api = ServiceHelper.GetService<ApiService>();
            api.Initialize(logging.LogError).SafeFireAndForget(e => e.LogException());

            var helpPage = ServiceHelper.GetService<HelpPageViewModel>();
            helpPage.Services =
            [
            ];

            logging.LogMessage(LocalLoggingService.LogLevel.Information, "App Built Successfully!");
            return app;
        }
    }
}
