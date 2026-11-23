using System.Collections.ObjectModel;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

// A QueryProperty teszi lehetővé, hogy a navigációból átadjuk az ID-t (?id=3)
[QueryProperty(nameof(CharacterId), "id")]
public class CharacterDetailViewModel : BaseViewModel
{
    private readonly ICharacterService _service;
    private int _characterId;
    private Character? _character;
    private Book? _book;

    public CharacterDetailViewModel(ICharacterService service)
    {
        _service = service;
        Relations = new ObservableCollection<string>(); // egyelőre szövegként tároljuk a megjelenítéshez
    }

    public int CharacterId
    {
        get => _characterId;
        set
        {
            _characterId = value;
            // Amikor megkapjuk az ID-t, rögtön betöltünk
            Task.Run(async () => await LoadAsync());
        }
    }

    public Character? Character
    {
        get => _character;
        set => SetProperty(ref _character, value);
    }

    public Book? Book
    {
        get => _book;
        set => SetProperty(ref _book, value);
    }

    public ObservableCollection<string> Relations { get; }

    public async Task LoadAsync()
    {
        if (CharacterId <= 0) return;

        Character = await _service.GetCharacterByIdAsync(CharacterId);
        if (Character == null) return;

        Book = await _service.GetBookByIdAsync(Character.BookId);

        var rels = await _service.GetRelationsWithDetailsAsync(CharacterId);
        Relations.Clear();
        foreach (var r in rels)
        {
            Relations.Add($"{r.Relation.RelationType}: {r.RelatedCharacter.Name} ({r.Relation.Note})");
        }
    }
}