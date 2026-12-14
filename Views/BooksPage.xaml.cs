using CharacterWiki.Models;
using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class BooksPage : ContentPage
{
    private readonly BooksViewModel _viewModel;

    public BooksPage(BooksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    // + gomb: új könyv hozzáadása
    private async void OnAddBookClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("BookEditPage");
    }

    // Kártyára kattintás: belépés a könyv szereplői közé
    private async void OnBookTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is Book book)
        {
            await Shell.Current.GoToAsync($"BookCharactersPage?bookId={book.Id}");
        }
    }
}