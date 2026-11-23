using System.Collections.ObjectModel;
using System.Windows.Input;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

public class CharactersViewModel : BaseViewModel
{
    private readonly ICharacterService _service;

    private string _searchText = string.Empty;
    private bool _isBusy;
    private bool _isEmpty;
    private Character? _selectedCharacter; // ÚJ MEZŐ

    public CharactersViewModel(ICharacterService service)
    {
        _service = service;
        Characters = new ObservableCollection<Character>();
        LoadCommand = new Command(async () => await LoadAsync());
        SearchCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<Character> Characters { get; }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public bool IsEmpty
    {
        get => _isEmpty;
        set => SetProperty(ref _isEmpty, value);
    }

    // ÚJ PROPERTY A KIVÁLASZTÁSHOZ ÉS NAVIGÁCIÓHOZ
    public Character? SelectedCharacter
    {
        get => _selectedCharacter;
        set
        {
            if (SetProperty(ref _selectedCharacter, value))
            {
                if (value != null)
                {
                    // Navigáció az adatlapra, átadva az ID-t
                    Shell.Current.GoToAsync($"characters/details?id={value.Id}");

                    // Visszaállítjuk null-ra, hogy újra lehessen kattintani ugyanarra
                    _selectedCharacter = null;
                    OnPropertyChanged(nameof(SelectedCharacter));
                }
            }
        }
    }

    public ICommand LoadCommand { get; }
    public ICommand SearchCommand { get; }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var all = await _service.GetCharactersAsync();

            // 1. LINQ: keresés több feltétellel (név)
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? all
                : all.Where(c => c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();

            Characters.Clear();
            foreach (var c in filtered)
                Characters.Add(c);

            IsEmpty = Characters.Count == 0;
        }
        finally
        {
            IsBusy = false;
        }
    }
}