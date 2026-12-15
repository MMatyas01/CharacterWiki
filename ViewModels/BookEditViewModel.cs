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

    private bool _isEditMode;
    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public BookEditViewModel(ICharacterService service)
    {
        _service = service;
        Title = "Új könyv";
        SaveCommand = new Command(async () => await SaveAsync());
        DeleteCommand = new Command(async () => await DeleteAsync());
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
                IsEditMode = true;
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

        if (TitleText.Length > 100)
        {
            await Shell.Current.DisplayAlert("Hiba", "A cím legfeljebb 100 karakter lehet!", "OK");
            return;
        }

        if (Author.Length > 100)
        {
            await Shell.Current.DisplayAlert("Hiba", "A szerző legfeljebb 100 karakter lehet!", "OK");
            return;
        }

        if (!int.TryParse(YearText, out int year) || year < 1900 || year > 2100)
        {
            await Shell.Current.DisplayAlert("Hiba", "A kiadás évének 1900 és 2100 között kell lennie!", "OK");
            return;
        }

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
        await Shell.Current.GoToAsync("..");
    }

    private async Task DeleteAsync()
    {
        if (string.IsNullOrEmpty(BookId) || !int.TryParse(BookId, out int id)) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Törlés megerősítése",
            "Biztosan törölni szeretnéd ezt a könyvet? A hozzá tartozó szereplők is törlődnek!",
            "Igen", "Nem");

        if (confirm)
        {
            await _service.DeleteBookAsync(id);
            await Shell.Current.GoToAsync("..");
            await Shell.Current.GoToAsync("..");
        }
    }
}