using System.Windows.Input;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

[QueryProperty(nameof(BookId), "id")]
public class BookEditViewModel : BaseViewModel
{
    private readonly ICharacterService _service;

    public string BookId { get; set; } = string.Empty;

    private string _titleText = string.Empty;
    public string TitleText
    {
        get => _titleText;
        set => SetProperty(ref _titleText, value);
    }

    private string _author = string.Empty;
    public string Author
    {
        get => _author;
        set => SetProperty(ref _author, value);
    }

    private string _genre = string.Empty;
    public string Genre
    {
        get => _genre;
        set => SetProperty(ref _genre, value);
    }

    private string _yearText = string.Empty;
    public string YearText
    {
        get => _yearText;
        set => SetProperty(ref _yearText, value);
    }

    public ICommand SaveCommand { get; }

    public BookEditViewModel(ICharacterService service)
    {
        _service = service;
        Title = "Új könyv";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public async Task LoadAsync()
    {
        if (!string.IsNullOrEmpty(BookId) && int.TryParse(BookId, out int id))
        {
            var existing = await _service.GetBookByIdAsync(id);
            if (existing != null)
            {
                TitleText = existing.Title;
                Author = existing.Author;
                Genre = existing.Genre;
                YearText = existing.Year.ToString();
                Title = "Könyv szerkesztése";
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(TitleText))
        {
            await Shell.Current.DisplayAlert("Hiba", "A cím megadása kötelező!", "OK");
            return;
        }

        int.TryParse(YearText, out int year);

        if (!string.IsNullOrEmpty(BookId) && int.TryParse(BookId, out int id))
        {
            var existing = await _service.GetBookByIdAsync(id);
            if (existing != null)
            {
                existing.Title = TitleText;
                existing.Author = Author;
                existing.Genre = Genre;
                existing.Year = year;
                await _service.UpdateBookAsync(existing);
            }
        }
        else
        {
            var newBook = new Book
            {
                Title = TitleText,
                Author = Author,
                Genre = Genre,
                Year = year
            };
            await _service.AddBookAsync(newBook);
        }

        await Shell.Current.GoToAsync("..");
    }
}