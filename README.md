# CharacterWiki

Személyes szereplő-adatbázis könyvekhez, .NET MAUI alapon.

## Miről szól?

Könyvek és azok szereplőinek nyilvántartása. Könyvekhez szereplőket lehet felvenni, szerkeszteni, törölni, valamint kapcsolatokat létrehozni a szereplők között.

## Fő funkciók

- Könyvek listázása, keresése, hozzáadása, szerkesztése és törlése
- Szereplők kezelése könyvenként (CRUD + keresés)
- Szereplő részletes adatlap (fontosság, megjelenések, leírás)
- Kapcsolatok kezelése szereplők között (típus + megjegyzés)
- Kapcsolt szereplőre kattintva helyben frissül az adatlap
- Statisztika panel (szereplők száma, átlagos fontosság, összes megjelenés, legfontosabb szereplő, szerepek szerinti megoszlás)
- Sötét / világos téma futásidőben váltható
- Beállítások képernyő (téma, keresés, rendezés, törlés megerősítése)

## Technológiák

- .NET MAUI (.NET 10)
- MVVM architektúra
- Helyi JSON tárolás (atomi írás)
- Függőséginjektálás (`ICharacterService`, `ISettingsService`)

## Futtatás

```bash
dotnet build
dotnet run -f net10.0-android
