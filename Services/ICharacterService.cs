using CharacterWiki.Models;

namespace CharacterWiki.Services;

public interface ICharacterService
{
    // Könyvek
    Task<List<Book>> GetBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task AddBookAsync(Book book);
    Task UpdateBookAsync(Book book);
    Task DeleteBookAsync(int id);

    // Szereplők
    Task<List<Character>> GetCharactersAsync();
    Task<Character?> GetCharacterByIdAsync(int id);
    Task AddCharacterAsync(Character character);
    Task UpdateCharacterAsync(Character character);
    Task DeleteCharacterAsync(int id);

    // Kapcsolatok
    Task<List<CharacterRelation>> GetRelationsAsync(int characterId);
    Task AddRelationAsync(CharacterRelation relation);
    Task DeleteRelationAsync(int id);

    Task<List<(CharacterRelation Relation, Character RelatedCharacter)>> GetRelationsWithDetailsAsync(int characterId);
}