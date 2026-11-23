namespace CharacterWiki.Models;

public class Character
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // "Főszereplő" / "Mellékszereplő" / "Ellenség" stb.
    public string Role { get; set; } = string.Empty;

    // N─1 kapcsolat: melyik könyvhöz tartozik
    public int BookId { get; set; }

    public Book? Book { get; set; }

    // 1─N kapcsolat: a szereplő kapcsolatai
    public List<CharacterRelation> Relations { get; set; } = new();
}
