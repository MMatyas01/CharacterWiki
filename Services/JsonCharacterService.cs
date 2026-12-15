using System.Text.Json;
using CharacterWiki.Models;

namespace CharacterWiki.Services;

public class JsonCharacterService : ICharacterService
{
    private readonly string _filePath;
    private List<Book> _books = new();
    private List<Character> _characters = new();
    private List<CharacterRelation> _relations = new();
    private bool _loaded;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonCharacterService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "characterwiki.json");
    }

    // ---------- Betöltés / mentés ----------

    private async Task EnsureLoadedAsync()
    {
        if (_loaded) return;

        if (File.Exists(_filePath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var data = JsonSerializer.Deserialize<StoreData>(json, JsonOptions);
                if (data is not null)
                {
                    _books = data.Books;
                    _characters = data.Characters;
                    _relations = data.Relations;
                }
            }
            catch (Exception)
            {
                // Sérült fájl esetén üres adattal indulunk
                _books = new();
                _characters = new();
                _relations = new();
            }
        }

        // Ideiglenes mintaadatok, amíg nincs felviteli képernyő
        if (_books.Count == 0)
        {
            _books.Add(new Book
            {
                Id = 1,
                Title = "A Gyűrűk Ura",
                Author = "J.R.R. Tolkien",
                Genre = "Fantasy",
                Year = 1954
            });

            _characters.Add(new Character
            {
                Id = 1,
                Name = "Frodo Baggins",
                Role = "Főszereplő",
                BookId = 1,
                Description = "A gyűrű hordozója.",
                AppearanceCount = 87,
                ImportanceLevel = 5
            });
            _characters.Add(new Character
            {
                Id = 2,
                Name = "Samwise Gamgee",
                Role = "Főszereplő",
                BookId = 1,
                Description = "Frodo hű társa.",
                AppearanceCount = 74,
                ImportanceLevel = 5
            });
            _characters.Add(new Character
            {
                Id = 3,
                Name = "Gollum",
                Role = "Ellenség",
                BookId = 1,
                Description = "A gyűrű megszállottja.",
                AppearanceCount = 42,
                ImportanceLevel = 4
            });

            await SaveAsync();
        }

        _loaded = true;
    }

    private async Task SaveAsync()
    {
        var data = new StoreData
        {
            Books = _books,
            Characters = _characters,
            Relations = _relations
        };

        var json = JsonSerializer.Serialize(data, JsonOptions);

        // Atomi írás: először temp fájlba, aztán átnevezés
        var tempPath = _filePath + ".tmp";
        await File.WriteAllTextAsync(tempPath, json);
        File.Move(tempPath, _filePath, overwrite: true);
    }

    // ---------- Könyvek ----------

    public async Task<List<Book>> GetBooksAsync()
    {
        await EnsureLoadedAsync();

        return _books.Select(b => new Book
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Year = b.Year,
            Characters = _characters.Where(c => c.BookId == b.Id).ToList()
        }).ToList();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        await EnsureLoadedAsync();
        var b = _books.FirstOrDefault(x => x.Id == id);
        if (b == null) return null;

        return new Book
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Year = b.Year,
            Characters = _characters.Where(c => c.BookId == b.Id).ToList()
        };
    }

    public async Task AddBookAsync(Book book)
    {
        await EnsureLoadedAsync();
        book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        _books.Add(book);
        await SaveAsync();
    }

    public async Task UpdateBookAsync(Book book)
    {
        await EnsureLoadedAsync();
        var index = _books.FindIndex(b => b.Id == book.Id);
        if (index >= 0)
        {
            _books[index] = book;
            await SaveAsync();
        }
    }

    public async Task DeleteBookAsync(int id)
    {
        await EnsureLoadedAsync();
        _books.RemoveAll(b => b.Id == id);
        // A könyvhöz tartozó szereplőket is töröljük
        _characters.RemoveAll(c => c.BookId == id);
        await SaveAsync();
    }

    // ---------- Szereplők ----------

    public async Task<List<Character>> GetCharactersAsync()
    {
        await EnsureLoadedAsync();
        return _characters.ToList();
    }

    public async Task<Character?> GetCharacterByIdAsync(int id)
    {
        await EnsureLoadedAsync();
        return _characters.FirstOrDefault(c => c.Id == id);
    }

    public async Task AddCharacterAsync(Character character)
    {
        await EnsureLoadedAsync();
        character.Id = _characters.Count == 0 ? 1 : _characters.Max(c => c.Id) + 1;
        _characters.Add(character);
        await SaveAsync();
    }

    public async Task UpdateCharacterAsync(Character character)
    {
        await EnsureLoadedAsync();
        var index = _characters.FindIndex(c => c.Id == character.Id);
        if (index >= 0)
        {
            _characters[index] = character;
            await SaveAsync();
        }
    }

    public async Task DeleteCharacterAsync(int id)
    {
        await EnsureLoadedAsync();
        _characters.RemoveAll(c => c.Id == id);
        _relations.RemoveAll(r => r.CharacterId == id || r.RelatedCharacterId == id);
        await SaveAsync();
    }

    // ---------- Kapcsolatok ----------

    public async Task<List<CharacterRelation>> GetRelationsAsync(int characterId)
    {
        await EnsureLoadedAsync();
        return _relations.Where(r => r.CharacterId == characterId).ToList();
    }

    public async Task AddRelationAsync(CharacterRelation relation)
    {
        await EnsureLoadedAsync();
        relation.Id = _relations.Count == 0 ? 1 : _relations.Max(r => r.Id) + 1;
        _relations.Add(relation);
        await SaveAsync();
    }

    public async Task DeleteRelationAsync(int id)
    {
        await EnsureLoadedAsync();
        _relations.RemoveAll(r => r.Id == id);
        await SaveAsync();
    }

    // ---------- Belső tároló osztály ----------

    private class StoreData
    {
        public List<Book> Books { get; set; } = new();
        public List<Character> Characters { get; set; } = new();
        public List<CharacterRelation> Relations { get; set; } = new();
    }

    public async Task<List<(CharacterRelation Relation, Character RelatedCharacter)>> GetRelationsWithDetailsAsync(int characterId)
    {
        await EnsureLoadedAsync();

        var result = _relations
            .Where(r => r.CharacterId == characterId)
            .Join(_characters,
                  r => r.RelatedCharacterId,
                  c => c.Id,
                  (r, c) => new ValueTuple<CharacterRelation, Character>(r, c))
            .ToList();

        return result;
    }
}