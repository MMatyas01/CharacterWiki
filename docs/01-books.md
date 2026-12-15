# Könyvek oldal

A **Könyvek** oldal az alkalmazás kezdőképernyője. Itt listázódnak a felvett könyvek.

## Funkciók

- **Keresőmező**: cím vagy szerző szerint szűr
- **„+” gomb**: új könyv hozzáadása
- **Kártyára kattintás**: belépés a könyv szereplői közé

## Képernyőkép

![Könyvek oldal](images/books.png)

## Működés

A `BooksViewModel` betölti a könyveket az `ICharacterService`-en keresztül, majd a `Books` ObservableCollection-be teszi őket. A keresőmező a `SearchText` property-n keresztül szűr (cím és szerző szerint, kis- és nagybetűtől függetlenül).

A kártyára kattintva a `BooksPage.xaml.cs` `OnBookTapped` eseménykezelője navigál a `BookCharactersPage`-re, átadva a könyv ID-ját.

## Üres állapot

Ha nincs könyv, a `IsEmpty` property igaz, és megjelenik a *„Nincs még könyv…”* üzenet.
