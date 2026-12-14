using ReqVeri.Domain.Brd;
using static ReqVeri.Domain.Brd.BrdTemplate;

namespace ReqVeri.Application.Gates;

/// <summary>
/// Section 15 of the template: the 22 completeness gates. This class runs the structural (code) part of every gate.
/// Gates that also need judgement end in <see cref="GateStatus.AwaitingAiReview"/> until the AI review passes them.
/// A gate only counts when it is <see cref="GateStatus.Passed"/>; nothing can override a gate.
/// </summary>
public static class CompletenessChecker
{
    public static IReadOnlyList<GateDefinition> Gates { get; } =
    [
        new(1, "Objectives and success measures are specific and measurable", GateCheckMethod.CodeAndAi),
        new(2, "Budget includes third-party and recurring costs", GateCheckMethod.CodeAndAi),
        new(3, "Every user role is defined, with what it can and cannot do", GateCheckMethod.Code),
        new(4, "Account management is defined: creation, onboarding, reset, deactivation", GateCheckMethod.Code),
        new(5, "Every Must requirement has at least one user story", GateCheckMethod.Code),
        new(6, "Every user story has acceptance criteria", GateCheckMethod.CodeAndAi),
        new(7, "Business rules cover all limits, calculations, approvals, and exceptions", GateCheckMethod.CodeAndAi),
        new(8, "Every key item has a status lifecycle with who can change each status", GateCheckMethod.CodeAndAi),
        new(9, "All information the business needs is listed, with its source", GateCheckMethod.Code),
        new(10, "Admin and master data the business must maintain is listed", GateCheckMethod.CodeAndAi),
        new(11, "Glossary covers the business terms used", GateCheckMethod.CodeAndAi),
        new(12, "All reports, documents, and notifications are defined", GateCheckMethod.Code),
        new(13, "Every dashboard is listed, with its Excel and PDF download needs and who may download", GateCheckMethod.Code),
        new(14, "UI/UX expectations are described: look and feel, devices, languages, accessibility, and reference screens", GateCheckMethod.CodeAndAi),
        new(15, "Constraints are stated: languages, platforms, hosting, security, deadline, budget", GateCheckMethod.Code),
        new(16, "Scale, availability, localization, and regulatory requirements are stated", GateCheckMethod.Code),
        new(17, "Dependencies and risks are listed with owners", GateCheckMethod.Code),
        new(18, "UAT, rollout, training, and post-launch support are defined", GateCheckMethod.Code),
        new(19, "Sign-off approvers and the change-control process are named", GateCheckMethod.Code),
        new(20, "Attachments are received: data, designs, samples", GateCheckMethod.Code),
        new(21, "No open question blocks a Must requirement", GateCheckMethod.Code),
        new(22, "The business owner has approved this tab", GateCheckMethod.Code),
    ];

    public static CompletenessReport Check(BrdDocument doc, GateContext? context = null)
    {
        context ??= GateContext.Empty;
        var results = Gates.Select(g => Evaluate(g, doc, context)).ToList();
        return new CompletenessReport(results, FindAssumptions(doc));
    }

    public static GateResult Evaluate(int gateNumber, BrdDocument doc, GateContext? context = null) =>
        Evaluate(Gates.Single(g => g.Number == gateNumber), doc, context ?? GateContext.Empty);

    private static GateResult Evaluate(GateDefinition gate, BrdDocument doc, GateContext ctx)
    {
        var f = new List<string>();
        switch (gate.Number)
        {
            case 1:
                RequireFields(doc, f, F.Objectives);
                break;
            case 2:
                RequireFields(doc, f, F.Budget);
                RequireRows(doc, f, T.Budget, 1, C.Item, C.Estimate, C.Recurrence, C.PaidBy);
                break;
            case 3:
                RequireRows(doc, f, T.Roles, 1, C.Role, C.Who, C.Goals, C.CanDo, C.CannotDo, C.Count);
                break;
            case 4:
                RequireFields(doc, f, [.. FieldKeys(2, "Account Management")]);
                break;
            case 5:
                CheckMustRequirementsHaveStories(doc, f);
                break;
            case 6:
                RequireRows(doc, f, T.Stories, 1, C.Role, C.Action, C.Benefit, C.AcceptanceCriteria, C.Requirement);
                RequireKnownRoles(doc, f, T.Stories, C.Role);
                break;
            case 7:
                RequireRows(doc, f, T.Rules, 1, C.Rule, C.AppliesTo, C.Exceptions);
                break;
            case 8:
                RequireRows(doc, f, T.Lifecycles, 1, C.Item, C.FromStatus, C.ToStatus, C.Who, C.Condition, C.Next);
                RequireKnownRoles(doc, f, T.Lifecycles, C.Who);
                RequireFields(doc, f, F.FinalStatuses, F.Cancellations);
                break;
            case 9:
                RequireRows(doc, f, T.Information, 1, C.Item, C.Details, C.Access, C.Source);
                RequireFields(doc, f, F.ImportData, F.Volume, F.Retention);
                break;
            case 10:
                RequireRows(doc, f, T.MasterData, 1, C.Item, C.Examples, C.MaintainedBy, C.Frequency);
                RequireFields(doc, f, F.AdminScreens);
                break;
            case 11:
                RequireRows(doc, f, T.Glossary, 1, C.TermEn, C.Meaning);
                break;
            case 12:
                RequireRows(doc, f, T.Reports, 0, C.Name, C.Purpose, C.Users, C.Frequency, C.Format, C.Logic);
                RequireRows(doc, f, T.Notifications, 0, C.Event, C.Who, C.Message, C.Channel);
                if (FilledRows(doc, T.Reports).Count == 0 && FilledRows(doc, T.Notifications).Count == 0)
                {
                    f.Add("List at least one report, document, or notification (sections 8 and 9).");
                }
                break;
            case 13:
                RequireRows(doc, f, T.Dashboards, 0, C.Name, C.Purpose, C.Users, C.Excel, C.Pdf, C.WhoMayDownload);
                if (FilledRows(doc, T.Dashboards).Count > 0)
                {
                    RequireFields(doc, f, [.. FieldKeys(8, "Dashboards and Exports")]);
                }
                break;
            case 14:
                RequireFields(doc, f, [.. FieldKeys(10)]);
                break;
            case 15:
                RequireFields(doc, f, F.Languages, F.Branding, F.Platforms, F.PreferredTech, F.Hosting, F.Integrations, F.Security, F.Deadline, F.Budget);
                break;
            case 16:
                RequireFields(doc, f,
                [
                    .. FieldKeys(11, "Scale and Availability"),
                    .. FieldKeys(11, "Localization"),
                    .. FieldKeys(11, "Regulatory and Data Rules"),
                ]);
                break;
            case 17:
                RequireRows(doc, f, T.Risks, 1, C.Item, C.Type, C.Owner, C.Impact, C.Mitigation);
                break;
            case 18:
                RequireFields(doc, f,
                [
                    .. FieldKeys(12, "User Acceptance Testing (UAT)"),
                    .. FieldKeys(12, "Rollout and Training"),
                    .. FieldKeys(12, "Support After Launch"),
                ]);
                break;
            case 19:
                RequireRows(doc, f, T.Approvers, 1, C.Approves, C.Approver, C.Role);
                RequireFields(doc, f, F.ChangeControl);
                break;
            case 20:
                return CheckAttachments(gate, doc, ctx);
            case 21:
                CheckOpenQuestions(doc, f);
                break;
            case 22:
                if (!ctx.SignedOff)
                {
                    f.Add("The business owner has not signed off this version of the BRD yet.");
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(gate), gate.Number, "Unknown gate.");
        }

        var status = f.Count > 0
            ? GateStatus.Failed
            : gate.Method == GateCheckMethod.Code ? GateStatus.Passed : GateStatus.AwaitingAiReview;
        return new GateResult(gate, status, f);
    }

    private static void CheckMustRequirementsHaveStories(BrdDocument doc, List<string> f)
    {
        RequireRows(doc, f, T.Requirements, 1, C.Requirement, C.Why, C.Priority, C.RequestedBy);

        var requirementIds = doc.Rows(T.Requirements).Select(r => r.Id.ToUpperInvariant()).ToHashSet();
        var linked = new HashSet<string>();
        foreach (var story in FilledRows(doc, T.Stories))
        {
            foreach (var id in Answers.SplitIds(story.Get(C.Requirement)))
            {
                if (requirementIds.Contains(id))
                {
                    linked.Add(id);
                }
                else
                {
                    f.Add($"{story.Id} links to {id}, which is not a business requirement in section 4.");
                }
            }
        }

        foreach (var must in MustRequirements(doc))
        {
            if (!linked.Contains(must.Id.ToUpperInvariant()))
            {
                f.Add($"{must.Id} is a Must requirement with no user story in section 5.");
            }
        }
    }

    private static void CheckOpenQuestions(BrdDocument doc, List<string> f)
    {
        var mustIds = MustRequirements(doc).Select(r => r.Id.ToUpperInvariant()).ToHashSet();
        foreach (var q in FilledRows(doc, T.OpenQuestions))
        {
            var answered = string.Equals(q.Get(C.Status).Trim(), "Answered", StringComparison.OrdinalIgnoreCase);
            if (answered && !Answers.IsAnswered(q.Get(C.Answer)))
            {
                f.Add($"{q.Id} is marked answered but has no answer.");
                continue;
            }
            if (!answered)
            {
                var blocked = Answers.SplitIds(q.Get(C.RelatedTo)).Where(mustIds.Contains).ToList();
                if (blocked.Count > 0)
                {
                    f.Add($"{q.Id} is still open and affects Must requirement {string.Join(", ", blocked)}.");
                }
            }
        }
    }

    private static GateResult CheckAttachments(GateDefinition gate, BrdDocument doc, GateContext ctx)
    {
        var f = new List<string>();
        var missing = new List<string>();
        foreach (var row in FilledRows(doc, T.Attachments))
        {
            var item = row.Get(C.Item);
            var needed = row.Get(C.Needed).Trim();
            if (!Answers.IsAnswered(needed))
            {
                f.Add($"Say whether you will provide \"{item}\" (section 13).");
            }
            else if (string.Equals(needed, "Yes", StringComparison.OrdinalIgnoreCase)
                     && !ctx.ReceivedAttachments.Contains(item, StringComparer.OrdinalIgnoreCase))
            {
                missing.Add(item);
            }
        }

        if (f.Count > 0)
        {
            f.AddRange(missing.Select(m => $"\"{m}\" has not been received yet."));
            return new GateResult(gate, GateStatus.Failed, f);
        }
        if (missing.Count > 0)
        {
            // Uploads arrive in milestone 2. Until then a promised attachment can't be received, so the gate can't pass.
            return new GateResult(gate, GateStatus.NotYetAvailable,
                missing.Select(m => $"\"{m}\" has not been received yet. Document upload arrives in the next release.").ToList());
        }
        return new GateResult(gate, GateStatus.Passed, []);
    }

    private static IEnumerable<BrdRow> MustRequirements(BrdDocument doc) =>
        FilledRows(doc, T.Requirements)
            .Where(r => string.Equals(r.Get(C.Priority).Trim(), "Must", StringComparison.OrdinalIgnoreCase));

    private static void RequireKnownRoles(BrdDocument doc, List<string> f, string tableKey, string roleColumn)
    {
        var roles = FilledRows(doc, T.Roles)
            .Select(r => r.Get(C.Role).Trim())
            .Where(Answers.IsAnswered)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var table = FindTable(tableKey)!;

        foreach (var row in FilledRows(doc, tableKey))
        {
            var value = row.Get(roleColumn).Trim();
            if (!Answers.IsAnswered(value) || Answers.IsAssumption(value))
            {
                continue;
            }
            var named = value.Split([',', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var role in named.Where(r => !roles.Contains(r)))
            {
                f.Add($"{table.Title}, {RowLabel(table, row)}: \"{role}\" is not a role in section 2.");
            }
        }
    }

    /// <summary>Requires each listed field to be answered.</summary>
    private static void RequireFields(BrdDocument doc, List<string> f, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (!Answers.IsAnswered(doc.GetField(key)))
            {
                var label = FindField(key)?.Label ?? key;
                f.Add($"Answer \"{label}\" (section {SectionOf(key)}).");
            }
        }
    }

    /// <summary>Requires at least <paramref name="minRows"/> filled rows, and every listed column filled in each of them.</summary>
    private static void RequireRows(BrdDocument doc, List<string> f, string tableKey, int minRows, params string[] columns)
    {
        var table = FindTable(tableKey)!;
        var section = Sections.First(s => s.Tables.Contains(table)).Number;
        var rows = FilledRows(doc, tableKey);

        if (rows.Count < minRows)
        {
            f.Add($"Add at least {minRows} row{(minRows == 1 ? "" : "s")} to \"{table.Title}\" (section {section}).");
        }

        foreach (var row in rows)
        {
            var missing = columns.Where(c => !Answers.IsAnswered(row.Get(c))).Select(c => table.Column(c).Label).ToList();
            if (missing.Count > 0)
            {
                f.Add($"{table.Title}, {RowLabel(table, row)}: fill in {string.Join(", ", missing)} (section {section}).");
            }
        }
    }

    /// <summary>Rows with at least one cell filled. Completely empty rows are ignored.</summary>
    private static List<BrdRow> FilledRows(BrdDocument doc, string tableKey) =>
        doc.Rows(tableKey).Where(r => r.Cells.Values.Any(Answers.IsAnswered)).ToList();

    private static string RowLabel(TableDef table, BrdRow row)
    {
        if (table.IdPrefix is not null)
        {
            return row.Id;
        }
        var first = row.Get(table.Columns[0].Key);
        return Answers.IsAnswered(first) ? $"\"{first.Trim()}\"" : "a row";
    }

    private static int SectionOf(string fieldKey) => int.Parse(fieldKey.AsSpan(0, fieldKey.IndexOf('.')));

    private static List<AssumptionNote> FindAssumptions(BrdDocument doc)
    {
        var notes = new List<AssumptionNote>();
        foreach (var section in Sections)
        {
            notes.AddRange(section.Fields
                .Where(fd => Answers.IsAssumption(doc.GetField(fd.Key)))
                .Select(fd => new AssumptionNote(section.Number, fd.Label)));

            foreach (var table in section.Tables)
            {
                foreach (var row in doc.Rows(table.Key))
                {
                    notes.AddRange(table.Columns
                        .Where(c => Answers.IsAssumption(row.Get(c.Key)))
                        .Select(c => new AssumptionNote(section.Number, $"{table.Title}, {RowLabel(table, row)}, {c.Label}")));
                }
            }
        }
        return notes;
    }
}
