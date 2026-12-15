# Szereplők oldal

A **Szereplők** oldal egy adott könyv szereplőit listázza.

## Funkciók

- **Keresőmező**: név, szerep vagy leírás szerint szűr
- **„✎” gomb**: a könyv szerkesztése
- **„+” gomb**: új szereplő hozzáadása
- **Statisztika panel**: szereplők száma, átlagos fontosság, összes megjelenés, legfontosabb szereplő, szerepek szerinti megoszlás
- **Kártyára kattintás**: belépés a szereplő részletes adatlapjára

## Képernyőkép

![Szereplők oldal](images/book-characters.png)

## Működés

A `BookCharactersViewModel` a `BookId` query paramétert kapja a navigációból, betölti a könyvet és a hozzá tartozó szereplőket. A statisztika panel LINQ lekérdezésekkel számol (Count, Average, Sum, OrderByDescending, GroupBy).

## Üres állapot

Ha a könyvnek nincs szereplője, a `IsEmpty` property igaz, és megjelenik a *„Nincs még szereplő…”* üzenet.