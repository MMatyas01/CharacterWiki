using System.Collections.ObjectModel;
using System.Windows.Input;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

[QueryProperty(nameof(CharacterId), "id")]
public class CharacterDetailViewModel : BaseViewModel
{
    private readonly ICharacterService _service;
    private Character? _character;
    private string _characterId = string.Empty;
    private List<RelationDisplayItem> _allRelations = new();

    public CharacterDetailViewModel(ICharacterService service)
    {
        _service = service;

        EditCommand = new Command(async () =>
        {
            if (Character != null)
            {
                await Shell.Current.GoToAsync($"CharacterEditPage?id={Character.Id}");
            }
        });

        DeleteCommand = new Command(async () =>
        {
            if (Character == null) return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Törlés megerősítése",
                $"Biztosan törölni szeretnéd: {Character.Name}?",
                "Igen", "Nem");

            if (confirm)
            {
                await _service.DeleteCharacterAsync(Character.Id);
                await Shell.Current.GoToAsync("..");
            }
        });

        AddRelationCommand = new Command(async () =>
        {
            if (Character != null)
            {
                await Shell.Current.GoToAsync($"RelationEditPage?characterId={Character.Id}&bookId={Character.BookId}");
            }
        });

        DeleteRelationCommand = new Command<CharacterRelation>(async (relation) =>
        {
            if (relation == null) return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Kapcsolat törlése",
                "Biztosan törölni szeretnéd ezt a kapcsolatot?",
                "Igen", "Nem");

            if (confirm)
            {
                await _service.DeleteRelationAsync(relation.Id);
                await LoadRelationsAsync();
            }
        });
    }

    public string CharacterId
    {
        get => _characterId;
        set
        {
            if (SetProperty(ref _characterId, value))
            {
                _ = LoadCharacterAsync();
            }
        }
    }

    public Character? Character
    {
        get => _character;
        set => SetProperty(ref _character, value);
    }

    public ObservableCollection<RelationDisplayItem> Relations { get; } = new();

    private string _relationSearchText = string.Empty;
    public string RelationSearchText
    {
        get => _relationSearchText;
        set
        {
            if (SetProperty(ref _relationSearchText, value))
                ApplyRelationsFilter();
        }
    }

    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand AddRelationCommand { get; }
    public ICommand DeleteRelationCommand { get; }

    public async Task LoadAsync()
    {
        await LoadCharacterAsync();
    }

    private async Task LoadCharacterAsync()
    {
        if (int.TryParse(CharacterId, out int id))
        {
            Character = null;
            var loaded = await _service.GetCharacterByIdAsync(id);
            Character = loaded;
            Title = Character?.Name ?? "Szereplő";
            await LoadRelationsAsync();
        }
    }

    private async Task LoadRelationsAsync()
    {
        if (Character == null) return;

        var relations = await _service.GetRelationsWithDetailsAsync(Character.Id);
        _allRelations.Clear();
        foreach (var (relation, relatedCharacter) in relations)
        {
            _allRelations.Add(new RelationDisplayItem
            {
                Relation = relation,
                RelatedCharacter = relatedCharacter
            });
        }
        ApplyRelationsFilter();
    }

    private void ApplyRelationsFilter()
    {
        IEnumerable<RelationDisplayItem> filtered;

        if (string.IsNullOrWhiteSpace(RelationSearchText))
        {
            filtered = _allRelations;
        }
        else
        {
            var search = RelationSearchText.Trim();
            filtered = _allRelations.Where(r =>
                (r.RelatedCharacterName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (r.RelationType?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (r.Note?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        Relations.Clear();
        foreach (var r in filtered)
            Relations.Add(r);
        HasNoRelations = Relations.Count == 0;
    }

    private bool _hasNoRelations;
    public bool HasNoRelations
    {
        get => _hasNoRelations;
        set => SetProperty(ref _hasNoRelations, value);
    }
}