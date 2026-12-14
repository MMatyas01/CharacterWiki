using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class BookEditPage : ContentPage
{
    private readonly BookEditViewModel _viewModel;

    public BookEditPage(BookEditViewModel viewModel)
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