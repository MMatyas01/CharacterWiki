using CharacterWiki.Services;

namespace CharacterWiki
{
    public partial class App : Application
    {
        public App(ISettingsService settings)
        {
            InitializeComponent();

            Application.Current!.UserAppTheme = settings.Theme switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}