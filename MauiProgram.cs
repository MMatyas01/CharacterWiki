using Microsoft.Extensions.Logging;
using CharacterWiki.Services;
using CharacterWiki.ViewModels;
using CharacterWiki.Views;

namespace CharacterWiki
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

            // Service
            builder.Services.AddSingleton<ICharacterService, JsonCharacterService>();
            builder.Services.AddSingleton<ISettingsService, SettingsService>();

            // ViewModels
            builder.Services.AddTransient<BooksViewModel>();
            builder.Services.AddTransient<BookCharactersViewModel>();
            builder.Services.AddTransient<CharacterDetailViewModel>();
            builder.Services.AddTransient<CharacterEditViewModel>();
            builder.Services.AddTransient<RelationEditViewModel>();
            builder.Services.AddTransient<BookEditViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            // Views
            builder.Services.AddTransient<BooksPage>();
            builder.Services.AddTransient<BookCharactersPage>();
            builder.Services.AddTransient<CharacterDetailPage>();
            builder.Services.AddTransient<CharacterEditPage>();
            builder.Services.AddTransient<RelationEditPage>();
            builder.Services.AddTransient<BookEditPage>();
            builder.Services.AddTransient<SettingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}