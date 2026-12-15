# Könyv szerkesztése

A **Könyv szerkesztése** oldal új könyv felvételére vagy meglévő szerkesztésére szolgál.

## Funkciók

- Cím (kötelező)
- Szerző
- Műfaj
- Kiadás éve (1900–2100)
- **Mentés** gomb
- **Törlés** gomb (csak szerkesztés módban)

## Képernyőkép

![Könyv szerkesztése](images/book-edit.png)

## Validáció

- Cím kötelező, max 100 karakter
- Szerző max 100 karakter
- Kiadás éve 1900 és 2100 között

## Működés

A `BookEditViewModel` a `BookId` query paramétert kapja. A `LoadAsync` betölti a meglévő könyvet, a `SaveAsync` menti a módosítást vagy új könyvet hoz létre, a `DeleteAsync` pedig megerősítés után törli a könyvet és a hozzá tartozó szereplőket.