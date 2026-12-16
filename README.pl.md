# RyzenTune Curve R8: podgląd kodu i interfejsu

> **Ostrzeżenie:** Narzędzie jest udostępniane bez gwarancji. Używasz go na własne ryzyko. W zakresie dozwolonym przez obowiązujące prawo autor nie ponosi odpowiedzialności za szkody w sprzęcie, utratę danych i niestabilność wynikające z użycia. Testy nie gwarantują stabilności. Nie podajemy żadnych ustawień na start.

[English](README.md)

RyzenTune Curve R8 to projekt dla Windows, który ocenia wyniki prób stabilności Curve Optimizer na AMD Ryzen. W podglądzie są oryginalne reguły i działające demo natywnego widoku Avalonia **Tuning Curve**, bez dostępu do sprzętu. To **nie jest pełna aplikacja**: nie ma tu obsługi sprzętu, sterowników, monitoringu komputera, prywatnych profili ani kodu zapisu w BIOS-ie.

![Oryginalny widok Tuning Curve uruchomiony jako odizolowane demo z fikcyjnymi danymi](docs/images/ryzentune-curve-demo.png)

- **Ocena dowodów:** odróżnia próbę z kompletem wymaganych wyników od awarii lub próby, której nie da się rzetelnie ocenić. Brak telemetrii, niepełna obserwacja WHEA albo nieznany stan odczytu blokują pozytywny wynik.
- **Reguła korekty:** ma osobne limity dla rdzeni i końcowej walidacji. Wylicza krok w stronę wartości neutralnej, ale nie stosuje go ani nie orzeka o stabilności procesora.
- **Demo interfejsu:** wyświetla oryginalny ekran i wykresy na fikcyjnych danych. Na ekranie ustawień zaawansowanych przyciski i pola sprzętowe też są odłączone i wyłączone.

Sprawdzenia korzystają wyłącznie z danych przykładowych. Nie przenoś wartości z kodu ani testów do ustawień sprzętu.

## Sprawdzenia bez dostępu do sprzętu

Wymagany jest .NET 8 SDK. Projekt sprawdzeń nie ma zależności NuGet.

    dotnet run --project checks/RyzenTune.DecisionChecks.csproj

Sprawdzenia działają w pamięci, a polecenie tworzy tylko standardowe pliki kompilacji. Nie uruchamia narzędzia Windows, nie rejestruje autostartu, nie czyta dziennika systemowego, nie włącza testu obciążeniowego ani nie zmienia ustawień.

[Drugi zrzut i jak działa demo](docs/screenshots.md) · [Zakres i pochodzenie kodu](docs/provenance.md)

## Licencja

W kopii źródeł nie znaleziono licencji projektu. Ten podgląd nie przyznaje licencji i nie opisujemy go jako open source. Zobacz [wyjaśnienie GitHuba dotyczące licencji repozytorium](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository). Ostrzeżenie nie stanowi licencji i nie ogranicza praw, które przysługują na mocy obowiązującego prawa.
