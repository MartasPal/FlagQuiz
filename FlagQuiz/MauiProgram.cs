using FlagQuiz.Repositories;
using FlagQuiz.Services;
using FlagQuiz.ViewModels;
using FlagQuiz.Views;

namespace FlagQuiz;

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

        // HttpClient for API
        builder.Services.AddSingleton(new HttpClient());

        // Services
        builder.Services.AddSingleton<ISettingsService, SettingsService>();
        builder.Services.AddSingleton<ICountriesApi, CountriesApi>();
        builder.Services.AddSingleton<IGameEngine, GameEngine>();

        // SQLite repository
        builder.Services.AddSingleton<IGameRepository>(_ =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "flagquiz.db3");
            return new GameRepository(dbPath);
        });

        // ViewModels
        builder.Services.AddTransient<GameViewModel>();
        builder.Services.AddTransient<ScoreViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // Views
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<ScorePage>();
        builder.Services.AddTransient<SettingsPage>();

        return builder.Build();
    }
}
