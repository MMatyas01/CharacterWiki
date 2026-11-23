using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class CharactersPage : ContentPage
{
    private readonly CharactersViewModel _viewModel;

    public CharactersPage(CharactersViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
