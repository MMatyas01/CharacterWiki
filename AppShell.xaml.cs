using CharacterWiki.Views;

namespace CharacterWiki;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("BookCharactersPage", typeof(BookCharactersPage));
        Routing.RegisterRoute("CharacterEditPage", typeof(CharacterEditPage));
        Routing.RegisterRoute("CharacterDetailPage", typeof(CharacterDetailPage));
        Routing.RegisterRoute("RelationEditPage", typeof(RelationEditPage));
        Routing.RegisterRoute("BookEditPage", typeof(BookEditPage));
        Routing.RegisterRoute("SettingsPage", typeof(SettingsPage));

    }
}