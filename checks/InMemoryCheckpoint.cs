namespace RyzenTune.Services;

// Fixture-only subset. It never acquires any system state or writes a file.
internal sealed class NativeCurveTuningCheckpoint
{
    public int Version { get; set; }
    public int CorrectionPolicyVersion { get; set; }
    public int ConfiguredMaximumCorrections { get; set; }
    public List<int> CoreCorrectionCounts { get; set; } = [];
    public int FinalCorrectionCount { get; set; }
}
