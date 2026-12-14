namespace CharacterWiki.Models;

public class RelationDisplayItem
{
    public CharacterRelation Relation { get; set; } = null!;
    public Character RelatedCharacter { get; set; } = null!;

    public string RelatedCharacterName => RelatedCharacter?.Name ?? string.Empty;
    public string RelationType => Relation?.RelationType ?? string.Empty;
    public string Note => Relation?.Note ?? string.Empty;
}