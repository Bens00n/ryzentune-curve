namespace RyzenTune.Services;

/// <summary>Versioned, deterministic correction policy. Never increases undervolt.</summary>
internal static class CurveCorrectionPolicy
{
    internal const int AdaptiveVersion = 1;
    internal const int LegacySchema = 5;
    internal const int AdaptiveSchema = 6;

    internal static bool SupportsCheckpoint(NativeCurveTuningCheckpoint checkpoint) =>
        (checkpoint.Version, checkpoint.CorrectionPolicyVersion) is (LegacySchema, 0)
            or (AdaptiveSchema, AdaptiveVersion);
    internal const int CoreLimit = 12;
    internal const int FinalLimit = 8;

    internal static bool HasValidCounters(NativeCurveTuningCheckpoint checkpoint) =>
        checkpoint.CorrectionPolicyVersion switch
        {
            0 => true, // Preserve the original session-wide budget for existing checkpoints.
            AdaptiveVersion => checkpoint.FinalCorrectionCount is >= 0 and <= FinalLimit
                && checkpoint.CoreCorrectionCounts.All(count => count is >= 0 and <= CoreLimit),
            _ => false
        };

    internal static bool HasCapacity(NativeCurveTuningCheckpoint checkpoint, int core, bool final)
    {
        if (core < 0 || core >= checkpoint.CoreCorrectionCounts.Count
            || !SupportsCheckpoint(checkpoint) || !HasValidCounters(checkpoint))
            return false;
        if (checkpoint.CorrectionPolicyVersion == AdaptiveVersion)
            return final ? checkpoint.FinalCorrectionCount < FinalLimit
                : checkpoint.CoreCorrectionCounts[core] < CoreLimit;

        var total = checkpoint.CoreCorrectionCounts.Sum(count => (long)count) + checkpoint.FinalCorrectionCount;
        return checkpoint.ConfiguredMaximumCorrections > 0 && total < checkpoint.ConfiguredMaximumCorrections;
    }

    internal static int Next(NativeCurveTuningCheckpoint checkpoint, int core, int previous,
        int legacyStep, bool final)
    {
        if (checkpoint.CorrectionPolicyVersion != AdaptiveVersion)
            return Math.Min(0, previous + legacyStep);
        // Two small corrections before larger retreats. No untested candidate is ever accepted.
        // Final validation always moves one point and has a separate reservation.
        var step = final ? 1 : Math.Min(3, 1 + checkpoint.CoreCorrectionCounts[core] / 2);
        return Math.Min(0, previous + step);
    }
}
