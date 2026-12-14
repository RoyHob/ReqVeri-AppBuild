using ReqVeri.Domain.Brd;

namespace ReqVeri.Domain.Projects;

/// <summary>One application a client wants built. Owned by exactly one client.</summary>
public sealed class ApplicationProject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public List<BrdVersion> Versions { get; set; } = [];
}

public enum BrdVersionState
{
    Draft,
    InReview,
    Approved,
    Superseded,
}

/// <summary>
/// One version of a project's BRD. A signed-off version is frozen; editing it creates the next version.
/// </summary>
public sealed class BrdVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProjectId { get; set; }

    public int Number { get; set; }

    public BrdVersionState State { get; set; } = BrdVersionState.Draft;

    public BrdDocument Document { get; set; } = new();

    /// <summary>Results of the last completeness check, or null if it has not run since the last edit.</summary>
    public List<GateResultRecord>? GateResults { get; set; }

    public DateTimeOffset? CheckedAt { get; set; }

    public string? SignedOffBy { get; set; }

    public DateTimeOffset? SignedOffAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}

/// <summary>Stored form of one gate's result.</summary>
public sealed class GateResultRecord
{
    public int Number { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<string> Findings { get; set; } = [];
}

/// <summary>Who did what, and when. Written for every change to a project and every Admin action.</summary>
public sealed class AuditEvent
{
    public long Id { get; set; }

    public DateTimeOffset At { get; set; }

    public string ActorId { get; set; } = string.Empty;

    public string ActorEmail { get; set; } = string.Empty;

    public Guid? ProjectId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Detail { get; set; } = string.Empty;
}
