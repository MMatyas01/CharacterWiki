# Szereplő szerkesztése

A **Szereplő szerkesztése** oldal új szereplő felvételére vagy meglévő szerkesztésére szolgál.

## Funkciók

- Név (kötelező)
- Szerep
- Leírás
- Fontosság csúszka (1–5)
- Megjelenések száma (nem negatív szám)
- **Mentés** gomb

## Képernyőkép

![Szereplő szerkesztése](images/character-edit.png)

## Validáció

- Név kötelező, max 80 karakter
- Szerep max 50 karakter
- Leírás max 500 karakter
- Megjelenések száma nem negatív
- Fontosság 1 és 5 között

## Működés

A `CharacterEditViewModel` a `CharacterId` (szerkesztés) vagy `BookId` (új szereplő) query paramétert kapja. A `LoadAsync` betölti a meglévő szereplőt, a `SaveAsync` pedig menti a módosítást vagy új szereplőt hoz létre.