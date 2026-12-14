using System.Collections.ObjectModel;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

[QueryProperty(nameof(BookId), "bookId")]
public class BookCharactersViewModel : BaseViewModel
{
    private readonly ICharacterService _service;
    private List<Character> _allCharacters = new();

    public BookCharactersViewModel(ICharacterService service)
    {
        _service = service;
        Characters = new ObservableCollection<Character>();
    }

    public ObservableCollection<Character> Characters { get; }

    private int _bookId;
    public int BookId
    {
        get => _bookId;
        set => SetProperty(ref _bookId, value);
    }

    private Book? _currentBook;
    public Book? CurrentBook
    {
        get => _currentBook;
        set => SetProperty(ref _currentBook, value);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public async Task LoadAsync()
    {
        if (BookId == 0) return;

        CurrentBook = await _service.GetBookByIdAsync(BookId);
        var all = await _service.GetCharactersAsync();
        _allCharacters = all.Where(c => c.BookId == BookId).ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        IEnumerable<Character> filtered;

        if (string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = _allCharacters;
        }
        else
        {
            var search = SearchText.Trim();
            filtered = _allCharacters.Where(c =>
                (c.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Role?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        filtered = filtered
            .OrderByDescending(c => c.ImportanceLevel)
            .ThenBy(c => c.Name);

        Characters.Clear();
        foreach (var c in filtered)
            Characters.Add(c);
    }
}