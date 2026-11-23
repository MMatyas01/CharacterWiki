namespace CharacterWiki.Models;

public class CharacterRelation
{
    public int Id { get; set; }

    // Kihez tartozik ez a kapcsolat
    public int CharacterId { get; set; }

    // Kire mutat a kapcsolat
    public int RelatedCharacterId { get; set; }

    // Pl. "testvér", "ellenség", "szövetséges"
    public string RelationType { get; set; } = string.Empty;

    public string Note { get; set; } = string.Empty;
}