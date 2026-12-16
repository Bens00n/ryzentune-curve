# Authentic screenshots / Prawdziwe zrzuty

Renderings of the original Avalonia Tuning Curve view, running in the separate safe demo with clearly labelled fictional data. These are not mockups, desktop captures, measurements from a CPU, or proof of a stable setting.

Rzeczywisty obraz oryginalnego widoku Avalonia po uruchomieniu osobnego demo z oznaczonymi danymi fikcyjnymi. To nie są makiety, zrzuty całego pulpitu, pomiary procesora ani dowód stabilności.

![Overview / Widok główny](images/ryzentune-curve-demo.png)

![Advanced section with controls disabled / Sekcja zaawansowana z nieaktywnymi polami](images/ryzentune-curve-controls-demo.png)

## Reproduction / Jak odtworzyć

The optional graphical demo requires a desktop and the .NET 8 SDK. Unlike the independent checks, it also needs its declared Avalonia NuGet packages. The default configuration does not search online. If the packages are not already cached and fetching them is desired, explicitly supply the NuGet source:

Opcjonalne demo graficzne wymaga pulpitu i .NET 8 SDK. W odróżnieniu od osobnych sprawdzeń korzysta także z pakietów Avalonia zapisanych w projekcie. Domyślna konfiguracja nie szuka pakietów w sieci. Jeśli nie ma ich w pamięci podręcznej i chcesz je pobrać, wskaż źródło NuGet:

    dotnet restore demo/RyzenTune.SafePreview.csproj --source https://api.nuget.org/v3/index.json
    dotnet build demo/RyzenTune.SafePreview.csproj --no-restore -c Release
    dotnet demo/bin/Release/net8.0/RyzenTune.SafePreview.dll --capture-review
    dotnet demo/bin/Release/net8.0/RyzenTune.SafePreview.dll --capture-advanced

Each capture opens the demo window, renders only that window, closes it, and creates a new named PNG in the working directory without overwriting an existing PNG. The render captures the Avalonia view using its own render target. It does not open the production application, load any hardware adapter, profile or recovery path, or read real system metrics.

Każde polecenie otwiera okno demo, renderuje wyłącznie to okno, zamyka je i tworzy nowy PNG w bieżącym katalogu, nie nadpisując istniejącego. Do zrzutu używa renderera samej Avaloni. Nie otwiera pełnej aplikacji, nie używa adaptera sprzętowego, profili ani wznawiania przerwanej sesji i nie odczytuje pomiarów komputera.
