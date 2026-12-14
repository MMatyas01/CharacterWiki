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

        if (!string.IsNullOrEmpty(CharacterId) && int.TryParse(CharacterId, out int id))
        {
            // Szerkesztés: újratöltjük a szereplőt az ID alapján
            var existing = await _service.GetCharacterByIdAsync(id);
            if (existing != null)
            {
                existing.Name = Name;
                existing.Role = Role;
                existing.Description = Description;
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
                BookId = int.TryParse(BookId, out int bid) ? bid : 0
            };
            await _service.AddCharacterAsync(newCharacter);
        }

        await Shell.Current.GoToAsync("..");
        await Shell.Current.GoToAsync("..");
    }
}