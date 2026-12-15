using System.Windows.Input;
using CharacterWiki.Models;
using CharacterWiki.Services;

namespace CharacterWiki.ViewModels;

[QueryProperty(nameof(BookId), "bookId")]
[QueryProperty(nameof(CharacterId), "id")]
public class CharacterEditViewModel : BaseViewModel
{
    private readonly ICharacterService _service;

    public string BookId { get; set; } = string.Empty;
    public string CharacterId { get; set; } = string.Empty;

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _role = string.Empty;
    public string Role
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    private double _importanceLevel = 1;
    public double ImportanceLevel
    {
        get => _importanceLevel;
        set => SetProperty(ref _importanceLevel, value);
    }

    private string _appearanceCountText = "0";
    public string AppearanceCountText
    {
        get => _appearanceCountText;
        set => SetProperty(ref _appearanceCountText, value);
    }

    public ICommand SaveCommand { get; }

    public CharacterEditViewModel(ICharacterService characterService)
    {
        _service = characterService;
        Title = "Új szereplő";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public async Task LoadAsync()
    {
        if (!string.IsNullOrEmpty(CharacterId) && int.TryParse(CharacterId, out int id))
        {
            var existing = await _service.GetCharacterByIdAsync(id);
            if (existing != null)
            {
                Name = existing.Name;
                Role = existing.Role;
                Description = existing.Description;
                ImportanceLevel = existing.ImportanceLevel;
                AppearanceCountText = existing.AppearanceCount.ToString();
                Title = "Szereplő szerkesztése";
            }
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("Hiba", "A név megadása kötelező!", "OK");
            return;
        }

        if (Name.Length > 80)
        {
            await Shell.Current.DisplayAlert("Hiba", "A név legfeljebb 80 karakter lehet!", "OK");
            return;
        }

        if (Role.Length > 50)
        {
            await Shell.Current.DisplayAlert("Hiba", "A szerep legfeljebb 50 karakter lehet!", "OK");
            return;
        }

        if (Description.Length > 500)
        {
            await Shell.Current.DisplayAlert("Hiba", "A leírás legfeljebb 500 karakter lehet!", "OK");
            return;
        }

        if (!int.TryParse(AppearanceCountText, out int appearanceCount) || appearanceCount < 0)
        {
            await Shell.Current.DisplayAlert("Hiba", "A megjelenések száma nem lehet negatív!", "OK");
            return;
        }

        int importance = (int)Math.Round(ImportanceLevel);
        if (importance < 1 || importance > 5)
        {
            await Shell.Current.DisplayAlert("Hiba", "A fontosság 1 és 5 között kell legyen!", "OK");
            return;
        }

        if (!string.IsNullOrEmpty(CharacterId) && int.TryParse(CharacterId, out int id))
        {
            var existing = await _service.GetCharacterByIdAsync(id);
            if (existing != null)
            {
                existing.Name = Name;
                existing.Role = Role;
                existing.Description = Description;
                existing.ImportanceLevel = importance;
                existing.AppearanceCount = appearanceCount;
                await _service.UpdateCharacterAsync(existing);
            }
        }
        else
        {
            var newCharacter = new Character
            {
                Name = Name,
                Role = Role,
                Description = Description,
                ImportanceLevel = importance,
                AppearanceCount = appearanceCount,
                BookId = int.TryParse(BookId, out int bid) ? bid : 0
            };
            await _service.AddCharacterAsync(newCharacter);
        }

        await Shell.Current.GoToAsync("..");
    }
}