using System.Collections.ObjectModel;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

public class BooksViewModel : BaseViewModel
{
    private readonly ICharacterService _service;
    private List<Book> _allBooks = new();
    private bool _isBusy;
    private string _searchText = string.Empty;

    public BooksViewModel(ICharacterService service)
    {
        _service = service;
        Books = new ObservableCollection<Book>();
    }

    public ObservableCollection<Book> Books { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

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
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _allBooks = await _service.GetBooksAsync();
            ApplyFilter();
            IsEmpty = Books.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<Book> filtered;

        if (string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = _allBooks;
        }
        else
        {
            var search = SearchText.Trim();
            filtered = _allBooks.Where(b =>
                (b.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (b.Author?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        Books.Clear();
        foreach (var b in filtered)
            Books.Add(b);
        IsEmpty = Books.Count == 0;
    }

    private bool _isEmpty;
    public bool IsEmpty
    {
        get => _isEmpty;
        set => SetProperty(ref _isEmpty, value);
    }
}