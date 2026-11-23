using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class CharacterDetailPage : ContentPage
{
    public CharacterDetailPage(CharacterDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}