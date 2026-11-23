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
            builder.Services.AddSingleton<ICharacterService, JsonCharacterService>();
            builder.Services.AddTransient<CharactersViewModel>();
            builder.Services.AddTransient<CharactersPage>();
            builder.Services.AddTransient<CharacterDetailViewModel>();
            builder.Services.AddTransient<CharacterDetailPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
