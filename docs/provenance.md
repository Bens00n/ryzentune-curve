# Scope and provenance / Zakres i pochodzenie

Copied unchanged from the audited RyzenTune Curve R8 source:
- **src/CertifiedEvidencePolicy.cs:** pure classification of evidence already provided by the caller.
- **src/CurveCorrectionPolicy.cs:** pure correction rules. The surrounding application calls these rules; neither file accesses hardware.
- **demo/SparklineControl.cs:** the original Avalonia chart control.

**demo/MainWindow.axaml** retains the original Tuning Curve layout with other tabs, their bindings and startup integration removed. **demo/PreviewApp.axaml** retains styles without app startup services. The synthetic data, isolated startup/capture entry point and independent tests are new for this preview. The full checkpoint store, production startup, hardware view models and service wiring are absent. Commands were removed; all action buttons and inputs are disabled.

The private application integrates **sp00n/ryzen-smu-cli** as a separate external process. The adapter is GPL-3.0 and is not included here. Its integration, external drivers, binaries, assets, firmware tools, privileged backends, logs and profiles are also excluded. The demo has declared package references to [Avalonia](https://github.com/AvaloniaUI/Avalonia/blob/main/licence.md); no framework package binaries or vendor source are bundled. These dependencies' licenses do not license this project's source.

PL: dwa pliki reguł i komponent wykresu skopiowano bez zmian ze źródeł R8. Widok Tuning Curve i style pochodzą z oryginalnego interfejsu; usunięto pozostałe karty, polecenia, produkcyjny start i podpięcie usług. Dane przykładowe, osobny start demo i testy w pamięci są nowe. Sterowników, adaptera zewnętrznego, prywatnych danych ani binariów nie ma w paczce.
