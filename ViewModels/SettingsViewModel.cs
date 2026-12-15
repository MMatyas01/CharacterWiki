using System.Windows.Input;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;

    public SettingsViewModel(ISettingsService settings)
    {
        _settings = settings;
        Title = "Beállítások";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public string[] ThemeOptions { get; } = { "System", "Light" };
    public string[] SortOptions { get; } = { "Importance", "Name" };

    private string _selectedTheme = "System";
    public string SelectedTheme
    {
        get => _selectedTheme;
        set => SetProperty(ref _selectedTheme, value);
    }

    private bool _caseSensitiveSearch;
    public bool CaseSensitiveSearch
    {
        get => _caseSensitiveSearch;
        set => SetProperty(ref _caseSensitiveSearch, value);
    }

    private string _selectedSort = "Importance";
    public string SelectedSort
    {
        get => _selectedSort;
        set => SetProperty(ref _selectedSort, value);
    }

    private bool _confirmDelete = true;
    public bool ConfirmDelete
    {
        get => _confirmDelete;
        set => SetProperty(ref _confirmDelete, value);
    }

    public ICommand SaveCommand { get; }

    public void Load()
    {
        // Ha a mentett téma nincs a listában (pl. régi "Dark"), "System"-re állítjuk
        var savedTheme = _settings.Theme;
        SelectedTheme = ThemeOptions.Contains(savedTheme) ? savedTheme : "System";

        CaseSensitiveSearch = _settings.CaseSensitiveSearch;

        var savedSort = _settings.DefaultSort;
        SelectedSort = SortOptions.Contains(savedSort) ? savedSort : "Importance";

        ConfirmDelete = _settings.ConfirmDelete;
    }

    private async Task SaveAsync()
    {
        _settings.Theme = SelectedTheme;
        _settings.CaseSensitiveSearch = CaseSensitiveSearch;
        _settings.DefaultSort = SelectedSort;
        _settings.ConfirmDelete = ConfirmDelete;

        if (Application.Current != null)
        {
            Application.Current.UserAppTheme = SelectedTheme switch
            {
                "Light" => AppTheme.Light,
                _ => AppTheme.Unspecified
            };
        }

        // Vissza a főoldalra (Könyvek)
        await Shell.Current.GoToAsync("//BooksPage");
    }
}