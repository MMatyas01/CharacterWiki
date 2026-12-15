# Kapcsolat szerkesztése

A **Kapcsolat szerkesztése** oldal új kapcsolat felvételére szolgál egy meglévő szereplőhöz.

## Funkciók

- **Kapcsolt szereplő** (Picker): a könyv összes többi szereplője
- **Kapcsolat típusa** (kötelező)
- **Megjegyzés**
- **Mentés** gomb

## Képernyőkép

![Kapcsolat szerkesztése](images/relation-edit.png)

## Validáció

- Kapcsolt szereplő kötelező
- Kapcsolat típusa kötelező, max 50 karakter
- Megjegyzés max 300 karakter

## Működés

A `RelationEditViewModel` a `CharacterId` és `BookId` query paramétert kapja. A `LoadAsync` betölti a könyv szereplőit (kivéve az aktuálisat), a `SaveAsync` pedig létrehozza a `CharacterRelation`-t.