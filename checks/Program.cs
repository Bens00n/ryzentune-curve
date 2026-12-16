using RyzenTune.Services;

var evidence = CertifiedEvidencePolicy.Shared;
var sample = new StabilityEvidenceFacts(
    true, true, true, true, true, true, true, true, true, true,
    false, false, false, false, []);
var passed = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new InvalidOperationException(description);
    passed++;
    Console.WriteLine($"PASS {description}");
}

Check(evidence.Evaluate(sample).CanCertifyPass, "complete synthetic evidence passes");
foreach (var failure in Enum.GetValues<EvidenceFailure>())
{
    var decision = evidence.Evaluate(sample with
    {
        InfrastructureFailures = [failure],
        RawCpuFailureDetected = true,
        CpuFailureAttributed = true,
    });
    Check(decision.Classification == StabilityEvidenceClassification.InvalidInfrastructure
        && !decision.CanCertifyPass && !decision.CanAutomaticallyCorrectCurve, $"fail closed: {failure}");
}
Check(!evidence.Evaluate(sample with { Cancelled = true }).CanCertifyPass, "cancelled does not pass");
Check(!evidence.Evaluate(sample with { TimedOut = true }).CanCertifyPass, "timed out does not pass");
Check(!evidence.Evaluate(sample with { ChecksumMatched = false }).CanAutomaticallyCorrectCurve,
    "unattributed checksum failure does not authorize correction");
Check(evidence.Evaluate(sample with
{
    ValidationPassed = false, RawCpuFailureDetected = true, CpuFailureAttributed = true,
}).CanAutomaticallyCorrectCurve, "attributed synthetic failure can enter correction policy");

var state = new NativeCurveTuningCheckpoint
{
    Version = CurveCorrectionPolicy.AdaptiveSchema,
    CorrectionPolicyVersion = CurveCorrectionPolicy.AdaptiveVersion,
    ConfiguredMaximumCorrections = 4,
    CoreCorrectionCounts = [0, 0],
};
Check(CurveCorrectionPolicy.HasCapacity(state, 0, final: false), "valid synthetic checkpoint");
Check(!CurveCorrectionPolicy.HasCapacity(state, -1, final: false), "invalid core rejected");
Check(CurveCorrectionPolicy.Next(state, 0, -6, 1, final: false) == -5, "synthetic correction moves toward zero");
Check(CurveCorrectionPolicy.Next(state, 0, 0, 1, final: true) == 0, "correction never crosses zero");
state.CoreCorrectionCounts[0] = CurveCorrectionPolicy.CoreLimit;
Check(!CurveCorrectionPolicy.HasCapacity(state, 0, final: false) &&
    CurveCorrectionPolicy.HasCapacity(state, 1, final: false), "per-core correction isolation");
state.FinalCorrectionCount = CurveCorrectionPolicy.FinalLimit;
Check(!CurveCorrectionPolicy.HasCapacity(state, 1, final: true) &&
    CurveCorrectionPolicy.HasCapacity(state, 1, final: false), "separate final correction reserve");
state.CorrectionPolicyVersion = int.MaxValue;
Check(!CurveCorrectionPolicy.HasCapacity(state, 0, final: false), "unsupported checkpoint fails closed");
Console.WriteLine($"{passed} in-memory checks passed. No hardware was touched.");
