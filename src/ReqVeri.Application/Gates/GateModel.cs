namespace ReqVeri.Application.Gates;

public enum GateCheckMethod
{
    /// <summary>Fully decided by structural rules in code.</summary>
    Code,

    /// <summary>Code checks the structure first; Claude then judges the content.</summary>
    CodeAndAi,
}

public enum GateStatus
{
    Passed,
    Failed,

    /// <summary>The code part passed; the AI review (milestone 3) has not passed it yet. Does not count as passed.</summary>
    AwaitingAiReview,

    /// <summary>The gate needs a capability that is not built yet (for example uploads). Does not count as passed.</summary>
    NotYetAvailable,
}

public sealed record GateDefinition(int Number, string Title, GateCheckMethod Method);

public sealed record GateResult(GateDefinition Gate, GateStatus Status, IReadOnlyList<string> Findings)
{
    public bool Passed => Status == GateStatus.Passed;
}

/// <summary>Facts about the project that are not inside the BRD answers.</summary>
public sealed record GateContext(bool SignedOff, IReadOnlyCollection<string> ReceivedAttachments)
{
    public static GateContext Empty { get; } = new(false, []);
}

public sealed record CompletenessReport(IReadOnlyList<GateResult> Results, IReadOnlyList<AssumptionNote> Assumptions)
{
    /// <summary>Every gate truly passed. There are no overrides.</summary>
    public bool AllPassed => Results.All(r => r.Passed);

    public int PassedCount => Results.Count(r => r.Passed);
}

/// <summary>An answer of "unknown" or "you decide", which the template records as an assumption.</summary>
public sealed record AssumptionNote(int Section, string Where);
