using System.Collections.ObjectModel;
using System.Windows.Input;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

[QueryProperty(nameof(CharacterId), "characterId")]
[QueryProperty(nameof(BookId), "bookId")]
public class RelationEditViewModel : BaseViewModel
{
    private readonly ICharacterService _service;

    public string CharacterId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;

    public ObservableCollection<Character> AvailableCharacters { get; } = new();

    private Character? _selectedCharacter;
    public Character? SelectedCharacter
    {
        get => _selectedCharacter;
        set => SetProperty(ref _selectedCharacter, value);
    }

    private string _relationType = string.Empty;
    public string RelationType
    {
        get => _relationType;
        set => SetProperty(ref _relationType, value);
    }

    private string _note = string.Empty;
    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public ICommand SaveCommand { get; }

    public RelationEditViewModel(ICharacterService service)
    {
        _service = service;
        Title = "Új kapcsolat";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public async Task LoadAsync()
    {
        if (!int.TryParse(CharacterId, out int currentId)) return;

        // Betöltjük az összes szereplőt, kivéve az aktuálisat
        var all = await _service.GetCharactersAsync();
        AvailableCharacters.Clear();
        foreach (var c in all.Where(c => c.Id != currentId))
            AvailableCharacters.Add(c);
    }

    private async Task SaveAsync()
    {
        if (SelectedCharacter == null)
        {
            await Shell.Current.DisplayAlert("Hiba", "Válassz ki egy szereplőt!", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(RelationType))
        {
            await Shell.Current.DisplayAlert("Hiba", "A kapcsolat típusa kötelező!", "OK");
            return;
        }

        if (RelationType.Length > 50)
        {
            await Shell.Current.DisplayAlert("Hiba", "A kapcsolat típusa legfeljebb 50 karakter lehet!", "OK");
            return;
        }

        if (Note.Length > 300)
        {
            await Shell.Current.DisplayAlert("Hiba", "A megjegyzés legfeljebb 300 karakter lehet!", "OK");
            return;
        }

        if (int.TryParse(CharacterId, out int charId))
        {
            var relation = new CharacterRelation
            {
                CharacterId = charId,
                RelatedCharacterId = SelectedCharacter.Id,
                RelationType = RelationType,
                Note = Note
            };

            await _service.AddRelationAsync(relation);
        }

        await Shell.Current.GoToAsync("..");
    }
}