using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace RyzenTune.SafePreview;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Length != 1 || args[0] is not ("--capture-review" or "--capture-advanced"))
        {
            Console.Error.WriteLine("Accepted: --capture-review or --capture-advanced.");
            Environment.ExitCode = 64;
            return;
        }

        PreviewApp.Advanced = args[0] == "--capture-advanced";
        AppBuilder.Configure<PreviewApp>().UsePlatformDetect().WithInterFont()
            .StartWithClassicDesktopLifetime([]);
    }
}

public sealed partial class PreviewApp : Application
{
    internal static bool Advanced { get; set; }
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow { DataContext = new PreviewData { ShowAdvanced = Advanced } };
            desktop.MainWindow = window;
            window.Opened += async (_, _) =>
            {
                await Task.Delay(550);
                if (Advanced)
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (window.FindControl<ScrollViewer>("CurveScroll") is { } scroll)
                            scroll.Offset = new Vector(0, 1000);
                    });
                    await Task.Delay(600);
                }
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    try
                    {
                        var bounds = window.ClientSize;
                        using var bitmap = new RenderTargetBitmap(
                            new PixelSize((int)bounds.Width, (int)bounds.Height),
                            new Vector(96, 96));
                        bitmap.Render(window);
                        // The sole app write: a new PNG in the dedicated review working directory.
                        using var png = File.Open(Advanced ? "original-curve-advanced.png" : "original-curve-demo.png", FileMode.CreateNew);
                        bitmap.Save(png);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine(ex.Message);
                        Environment.ExitCode = 3;
                    }
                    finally
                    {
                        window.Close();
                    }
                });
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}

public sealed partial class MainWindow : Window
{
    public MainWindow() => AvaloniaXamlLoader.Load(this);
}

public sealed class PreviewData
{
    public bool ShowAdvanced { get; init; }
    public int SelectedNavigationIndex => 0;
    public string MonitoringStatus => "DEMO • dane fikcyjne, bez monitoringu";
    public string CpuSummary => "Dane syntetyczne • tylko podgląd • bez danych tego komputera";
    public bool ShowRecoveryAlert => false;
    public string RecoveryAlertTitle => "";
    public string RecoveryAlertMessage => "";
    public string CurveSessionState => "SYMULACJA";
    public string CurveCurrentCoreText => "Przykład 2";
    public string CurveIterationText => "Etap 1 / 2";
    public string CurveRuntimeText => "Podgląd";
    public double NativeTuningProgress => 36;
    public string CurveSessionProgressText => "36% • fikcyjny przebieg";
    public string NativeTuningUserStatus => "Zrzut bez zapisu, pomiaru temperatury ani testu procesora.";
    public string DiagnosticStatus => "Przyciski w tym podglądzie są nieaktywne.";
    public string FirmwareSettingsText => "Nie odczytano platformy ani ustawień BIOS.";
    public bool CanResumeNativeTuning => false;
    public bool CanCancelNativeTuning => false;
    public bool CanReviewDeferredCurve => false;
    public bool CanEndInterruptedCurveWithoutWrite => false;
    public bool CanApplyRememberedCurve => false;
    public bool IsDiagnosticRunning => false;
    public double DiagnosticProgress => 0;
    public bool CanApplyManualCurve => false;
    public bool CanSaveCurveToBios => false;
    public string CurveBiosWriteStatus => "Wyłączone w demonstracji.";
    public string ManualCurveStatus => "–";
    public decimal ManualAllCoreValue => 0;
    public CoreDemo[] ManualCurveCores => [];
    public CoreDemo[] CurveCores =>
    [
        new("A","Sprawdzony"),
        new("B","W kolejce"),
        new("C","Brak danych"),
        new("D","W kolejce"),
    ];
    public MetricDemo PptHistory => new("Przykład", [13,17,18,14,19,21,17,22,18]);
    public MetricDemo TdcHistory => new("Przykład", [16,13,16,19,24,17,20,19,22]);
    public MetricDemo EdcHistory => new("Przykład", [28,22,25,31,25,32,28,30,26]);
    public MetricDemo TemperatureHistory => new("Przykład", [25,28,32,34,32,32,34,29,30]);
    public MetricDemo ClockHistory => new("Przykład", [31,27,34,29,40,41,38,34,38]);
}
public sealed record MetricDemo(string CurrentText, double[] Samples)
{
    public string MinimumText => "fixture";
    public string MaximumText => "";
}
public sealed record CoreDemo(string Core,string Value)
{
    public IBrush Border => Brushes.SlateGray;
}
