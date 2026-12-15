using CharacterWiki.Models;
using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class BookCharactersPage : ContentPage
{
    private readonly BookCharactersViewModel _viewModel;

    public BookCharactersPage(BookCharactersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.BookId > 0)
        {
            await _viewModel.LoadAsync();
        }
    }

    private async void OnAddCharacterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"CharacterEditPage?bookId={_viewModel.BookId}");
    }

    private async void OnCharacterTapped(object sender, TappedEventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is Character character)
        {
            await Shell.Current.GoToAsync($"CharacterDetailPage?id={character.Id}");
        }
    }
    private async void OnEditBookClicked(object sender, EventArgs e)
    {
        if (_viewModel.BookId > 0)
        {
            await Shell.Current.GoToAsync($"BookEditPage?id={_viewModel.BookId}");
        }
    }
}