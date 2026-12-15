namespace CharacterWiki.Services;

public interface ISettingsService
{
    string Theme { get; set; } // "System", "Light", "Dark"
    bool CaseSensitiveSearch { get; set; }
    string DefaultSort { get; set; } // "Name", "Importance"
    bool ConfirmDelete { get; set; }
}

public class SettingsService : ISettingsService
{
    public string Theme
    {
        get => Preferences.Default.Get("Theme", "System");
        set => Preferences.Default.Set("Theme", value);
    }

    public bool CaseSensitiveSearch
    {
        get => Preferences.Default.Get("CaseSensitiveSearch", false);
        set => Preferences.Default.Set("CaseSensitiveSearch", value);
    }

    public string DefaultSort
    {
        get => Preferences.Default.Get("DefaultSort", "Importance");
        set => Preferences.Default.Set("DefaultSort", value);
    }

    public bool ConfirmDelete
    {
        get => Preferences.Default.Get("ConfirmDelete", true);
        set => Preferences.Default.Set("ConfirmDelete", value);
    }
}