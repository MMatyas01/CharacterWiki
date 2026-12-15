# Szereplő részletes adatlap

A **Szereplő részletes adatlap** egy szereplő minden adatát megjeleníti, valamint a kapcsolatait.

## Funkciók

- Név, szerep, fontosság, megjelenések száma, leírás
- **Kapcsolatok listája**: kapcsolt szereplő neve, kapcsolat típusa, megjegyzés
- **Keresőmező a kapcsolatokhoz**: név, típus vagy megjegyzés szerint szűr
- **Kapcsolt szereplőre kattintás**: helyben frissül az adatlap (nincs navigációs loop)
- **„Kapcsolat hozzáadása” gomb**: új kapcsolat felvétele
- **„Szerkesztés” gomb**: a szereplő szerkesztése
- **„Törlés” gomb**: a szereplő törlése (megerősítéssel)

## Képernyőkép

![Szereplő részletes adatlap](images/character-detail.png)

## Működés

A `CharacterDetailViewModel` a `CharacterId` query paramétert kapja. A `LoadCharacterAsync` betölti a szereplőt, majd a `LoadRelationsAsync` a `GetRelationsWithDetailsAsync` metódussal lekéri a kapcsolatokat és a kapcsolt szereplőket.

A kapcsolt szereplőre kattintva nem navigálunk, hanem a `CharacterId` property-t állítjuk be, ami újratölti az adatlapot – így a vissza gomb mindig egy lépésben a listára visz vissza.

## Üres állapot

Ha nincs kapcsolat, a `HasNoRelations` property igaz, és megjelenik a *„Nincs még kapcsolat…”* üzenet.