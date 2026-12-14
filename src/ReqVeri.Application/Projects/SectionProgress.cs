using ReqVeri.Domain.Brd;

namespace ReqVeri.Application.Projects;

/// <summary>How much of a section is filled in: answered questions plus tables that have at least one filled row.</summary>
public sealed record SectionProgress(int Section, int Answered, int Total)
{
    public bool Complete => Answered == Total;

    public static SectionProgress For(SectionDef section, BrdDocument doc)
    {
        var fields = section.Fields.ToList();
        var tables = section.Tables.ToList();
        var answered = fields.Count(f => Answers.IsAnswered(doc.GetField(f.Key)))
            + tables.Count(t => doc.Rows(t.Key).Any(r => t.Columns.All(c => c.Optional || Answers.IsAnswered(r.Get(c.Key)))));
        return new SectionProgress(section.Number, answered, fields.Count + tables.Count);
    }
}
