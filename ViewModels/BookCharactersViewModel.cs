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

    // --- Statisztika property-k ---
    private int _characterCount;
    public int CharacterCount
    {
        get => _characterCount;
        set => SetProperty(ref _characterCount, value);
    }

    private double _averageImportance;
    public double AverageImportance
    {
        get => _averageImportance;
        set => SetProperty(ref _averageImportance, value);
    }

    private int _totalAppearances;
    public int TotalAppearances
    {
        get => _totalAppearances;
        set => SetProperty(ref _totalAppearances, value);
    }

    private string _mostImportantCharacter = string.Empty;
    public string MostImportantCharacter
    {
        get => _mostImportantCharacter;
        set => SetProperty(ref _mostImportantCharacter, value);
    }

    public ObservableCollection<string> RoleStats { get; } = new();

    public async Task LoadAsync()
    {
        if (BookId == 0) return;

        CurrentBook = null;
        var loadedBook = await _service.GetBookByIdAsync(BookId);
        CurrentBook = loadedBook;

        var all = await _service.GetCharactersAsync();
        _allCharacters = all.Where(c => c.BookId == BookId).ToList();

        ApplyFilter();
        CalculateStatistics();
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
        IsEmpty = Characters.Count == 0;
    }

    private void CalculateStatistics()
    {
        // 1. Szereplők száma (Count)
        CharacterCount = _allCharacters.Count;

        // 2. Átlagos fontosság (Average)
        AverageImportance = _allCharacters.Count > 0
            ? _allCharacters.Average(c => c.ImportanceLevel)
            : 0;

        // 3. Összes megjelenés (Sum)
        TotalAppearances = _allCharacters.Sum(c => c.AppearanceCount);

        // 4. Legfontosabb szereplő (OrderByDescending + FirstOrDefault)
        var mostImportant = _allCharacters
            .OrderByDescending(c => c.ImportanceLevel)
            .ThenByDescending(c => c.AppearanceCount)
            .FirstOrDefault();
        MostImportantCharacter = mostImportant != null
            ? $"{mostImportant.Name} ({mostImportant.ImportanceLevel}/5 ★)"
            : "Nincs adat";

        // 5. Szerepek szerinti csoportosítás (GroupBy + Count)
        RoleStats.Clear();
        var grouped = _allCharacters
            .GroupBy(c => string.IsNullOrWhiteSpace(c.Role) ? "Egyéb" : c.Role)
            .Select(g => new
            {
                Role = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        foreach (var g in grouped)
        {
            RoleStats.Add($"{g.Role}: {g.Count} fő");
        }
    }
    private bool _isEmpty;
    public bool IsEmpty
    {
        get => _isEmpty;
        set => SetProperty(ref _isEmpty, value);
    }
}