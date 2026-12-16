namespace RyzenTune.Services;

/// <summary>Safety classification of already collected stability evidence. It never acquires hardware evidence itself.</summary>
internal enum StabilityEvidenceClassification
{
    CertifiedEvidence,
    DiagnosticEvidence,
    InvalidInfrastructure
}

internal enum EvidenceFailure
{
    AffinityViolation,
    PlacementUnavailable,
    PlatformContextInvalid,
    TelemetryUnavailable,
    WheaObservationIncomplete,
    ChecksumOracleUnavailable,
    WorkerExitUnconfirmed,
    TransportStateUnknown,
    HardwareReadbackUnknown
}

internal sealed record StabilityEvidenceFacts(
    bool PlatformContextValid,
    bool AffinityEvidenceValid,
    bool TelemetryEvidenceValid,
    bool WheaObservationComplete,
    bool ChecksumOracleAvailable,
    bool ChecksumMatched,
    bool WorkerExitConfirmed,
    bool ValidationPassed,
    bool HardwareReadbackVerified,
    bool TransportStateKnown,
    bool Cancelled,
    bool TimedOut,
    bool RawCpuFailureDetected,
    bool CpuFailureAttributed,
    IReadOnlyCollection<EvidenceFailure> InfrastructureFailures);

internal sealed record CertifiedEvidenceDecision(
    StabilityEvidenceClassification Classification,
    IReadOnlyCollection<EvidenceFailure> InfrastructureFailures,
    bool RawCpuFailureDetected,
    bool IsCpuInstability,
    bool CanCertifyPass,
    bool CanUsePerCoreStabilityEvidence,
    bool CanAutomaticallyCorrectCurve,
    string Reason);

/// <summary>
/// The single authority for deciding whether an already measured validation result can be certified.
/// Raw CPU signals are retained as diagnostic evidence, but missing infrastructure evidence always wins.
/// </summary>
internal sealed class CertifiedEvidencePolicy
{
    public static CertifiedEvidencePolicy Shared { get; } = new();

    public CertifiedEvidenceDecision Evaluate(StabilityEvidenceFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);

        var failures = new HashSet<EvidenceFailure>(facts.InfrastructureFailures);
        if (!facts.PlatformContextValid)
            failures.Add(EvidenceFailure.PlatformContextInvalid);
        if (!facts.AffinityEvidenceValid)
            failures.Add(EvidenceFailure.AffinityViolation);
        if (!facts.TelemetryEvidenceValid)
            failures.Add(EvidenceFailure.TelemetryUnavailable);
        if (!facts.WheaObservationComplete)
            failures.Add(EvidenceFailure.WheaObservationIncomplete);
        if (!facts.ChecksumOracleAvailable)
            failures.Add(EvidenceFailure.ChecksumOracleUnavailable);
        if (!facts.WorkerExitConfirmed)
            failures.Add(EvidenceFailure.WorkerExitUnconfirmed);
        if (!facts.HardwareReadbackVerified)
            failures.Add(EvidenceFailure.HardwareReadbackUnknown);
        if (!facts.TransportStateKnown)
            failures.Add(EvidenceFailure.TransportStateUnknown);

        var orderedFailures = failures.OrderBy(value => value).ToArray();
        if (orderedFailures.Length > 0)
        {
            return new CertifiedEvidenceDecision(
                StabilityEvidenceClassification.InvalidInfrastructure,
                orderedFailures,
                facts.RawCpuFailureDetected,
                false,
                false,
                false,
                false,
                $"InvalidInfrastructure: {string.Join(", ", orderedFailures)}.");
        }

        if (facts.Cancelled)
        {
            return Diagnostic(facts, "ValidationCancelled");
        }

        if (facts.TimedOut)
        {
            return Diagnostic(facts, "ValidationTimedOut");
        }

        if (facts.RawCpuFailureDetected || !facts.ChecksumMatched)
        {
            var attributed = facts.RawCpuFailureDetected && facts.CpuFailureAttributed;
            return new CertifiedEvidenceDecision(
                StabilityEvidenceClassification.DiagnosticEvidence,
                [],
                facts.RawCpuFailureDetected,
                attributed,
                false,
                false,
                attributed,
                attributed ? "AttributedCpuFailure" : "UnattributedCpuOrChecksumFailure");
        }

        if (!facts.ValidationPassed)
        {
            return Diagnostic(facts, "ValidationDidNotPass");
        }

        return new CertifiedEvidenceDecision(
            StabilityEvidenceClassification.CertifiedEvidence,
            [],
            false,
            false,
            true,
            true,
            false,
            "AllRequiredEvidenceConfirmed");
    }

    private static CertifiedEvidenceDecision Diagnostic(StabilityEvidenceFacts facts, string reason) => new(
        StabilityEvidenceClassification.DiagnosticEvidence,
        [],
        facts.RawCpuFailureDetected,
        false,
        false,
        false,
        false,
        reason);
}
