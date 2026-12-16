# RyzenTune Curve R8: source and UI preview

> **Warning:** This tool is provided without warranty. Use it at your own risk. To the extent permitted by applicable law, the author is not liable for hardware damage, data loss, or instability resulting from its use. Tests do not guarantee stability. No starting settings are recommended.

[Polski](README.pl.md)

RyzenTune Curve R8 is a Windows project for evaluating AMD Ryzen Curve Optimizer stability. This preview contains original decision rules and a working, hardware-free demo of its native Avalonia **Tuning Curve** view. It is **not the full application**. There is no runnable tuner, hardware backend, driver, system monitoring, personal profile, or BIOS writing code here.

![Original Tuning Curve view running as an isolated demo with fictional data](docs/images/ryzentune-curve-demo.png)

- **Evidence classifier:** separates a pass with all required signals from an incomplete result or a confirmed test failure. Missing telemetry, incomplete WHEA observation, or unknown readback prevents a pass.
- **Correction policy:** uses separate budgets for individual cores and final validation. It computes a step toward neutrality; it does not apply the step or decide that a processor is stable.
- **UI demo:** renders the original Curve page and chart control with fictional data. Hardware actions are disconnected and disabled, including when the advanced section is shown.

The included checks use synthetic data only. Their results say nothing about your CPU or its safe settings. Do not copy settings from the source or tests into your firmware.

## Run the offline checks

With the .NET 8 SDK, run the following command. The check project has no NuGet dependencies.

    dotnet run --project checks/RyzenTune.DecisionChecks.csproj

The checks run in memory and write only standard build artifacts. They do not start the Windows tool, register autostart, read the system event log, start a stress workload or adjust settings.

[Second screenshot and how the demo runs](docs/screenshots.md) · [Scope and provenance](docs/provenance.md)

## License

No project license was found in the source snapshot, and this preview does not grant one. It is not described as open source. See [GitHub’s guidance on repository licensing](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository). The safety notice is not a license and does not limit rights protected by applicable law.
