# Beállítások

A **Beállítások** oldal lehetővé teszi az alkalmazás viselkedésének testreszabását.

## Funkciók

- **Téma**: System / Light
- **Keresés kis- és nagybetű érzékenység**: igen/nem
- **Alapértelmezett rendezés**: Importance / Name
- **Megerősítő kérdés törlésnél**: igen/nem
- **Mentés** gomb

## Képernyőkép

![Beállítások](images/settings.png)

## Működés

A `SettingsService` a MAUI `Preferences` osztályát használja, így a beállítások túlélik az alkalmazás újraindítását. A `SettingsViewModel` betölti a mentett értékeket, a `SaveAsync` pedig menti és alkalmazza a témát (`Application.Current.UserAppTheme`).

A mentés után a `Shell.Current.GoToAsync("//BooksPage")` visszavisz a főoldalra.