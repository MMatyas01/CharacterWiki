# Adatmodell

Az alkalmazás három fő entitást használ, amelyek kapcsolatban állnak egymással.

## Entitások

### Book

- `Id` (int)
- `Title` (string)
- `Author` (string)
- `Genre` (string)
- `Year` (int)
- `Characters` (List<Character>)

### Character

- `Id` (int)
- `Name` (string)
- `Description` (string)
- `Role` (string)
- `BookId` (int)
- `Book` (Book)
- `ImportanceLevel` (int, 1–5)
- `AppearanceCount` (int)
- `Relations` (List<CharacterRelation>)

### CharacterRelation

- `Id` (int)
- `CharacterId` (int)
- `RelatedCharacterId` (int)
- `RelationType` (string)
- `Note` (string)

### RelationDisplayItem

Segédosztály a kapcsolatok megjelenítéséhez:

- `Relation` (CharacterRelation)
- `RelatedCharacter` (Character)
- `RelatedCharacterName` (string)
- `RelationType` (string)
- `Note` (string)

## Kapcsolatok

- **Book – Character**: egy könyvhöz több szereplő tartozik (`BookId`)
- **Character – CharacterRelation**: egy szereplőhöz több kapcsolat tartozik (`CharacterId`)
- **CharacterRelation – Character**: a kapcsolat egy másik szereplőre mutat (`RelatedCharacterId`)

## Tárolás

A `JsonCharacterService` egyetlen JSON fájlba menti az adatokat:
