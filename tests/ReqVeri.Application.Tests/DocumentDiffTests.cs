using ReqVeri.Application.Projects;
using ReqVeri.Domain.Brd;
using static ReqVeri.Domain.Brd.BrdTemplate;

namespace ReqVeri.Application.Tests;

public class DocumentDiffTests
{
    [Fact]
    public void Describes_field_and_row_changes()
    {
        var before = BrdDocument.CreateFromTemplate();
        var after = before.Clone();
        after.SetField(F.Deadline, "June 2027");
        after.AddRow(T.Requirements).Set(C.Requirement, "Orders");
        after.Rows(T.Budget)[0].Set(C.Estimate, "5,000 SAR");

        var changes = DocumentDiff.Describe(before, after);

        Assert.Contains("Deadline: \"\" -> \"June 2027\"", changes);
        Assert.Contains("Business requirements: added row BR1", changes);
        Assert.Contains(changes, c => c.StartsWith("Budget detail, row ") && c.Contains("estimate: \"\" -> \"5,000 SAR\""));
    }

    [Fact]
    public void Whitespace_only_edits_are_not_changes()
    {
        var before = BrdDocument.CreateFromTemplate();
        before.SetField(F.Deadline, "June");
        var after = before.Clone();
        after.SetField(F.Deadline, "June  ");

        Assert.Empty(DocumentDiff.Describe(before, after));
    }
}
