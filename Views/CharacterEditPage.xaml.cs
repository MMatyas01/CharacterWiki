using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class CharacterEditPage : ContentPage
{
    private readonly CharacterEditViewModel _viewModel;

    public CharacterEditPage(CharacterEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}