using CharacterWiki.Views;

namespace CharacterWiki;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("characters/details", typeof(CharacterDetailPage));
    }
}