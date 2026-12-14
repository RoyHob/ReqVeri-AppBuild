using ReqVeri.Domain.Brd;

namespace ReqVeri.Application.Projects;

/// <summary>Describes what changed between two versions of the answers, for the audit log.</summary>
public static class DocumentDiff
{
    public static IReadOnlyList<string> Describe(BrdDocument before, BrdDocument after)
    {
        var changes = new List<string>();

        foreach (var key in before.Fields.Keys.Union(after.Fields.Keys).Order(StringComparer.Ordinal))
        {
            var old = before.GetField(key);
            var now = after.GetField(key);
            if (!string.Equals(old.Trim(), now.Trim(), StringComparison.Ordinal))
            {
                var label = BrdTemplate.FindField(key)?.Label ?? key;
                changes.Add($"{label}: \"{Shorten(old)}\" -> \"{Shorten(now)}\"");
            }
        }

        foreach (var tableKey in before.Tables.Keys.Union(after.Tables.Keys).Order(StringComparer.Ordinal))
        {
            var title = BrdTemplate.FindTable(tableKey)?.Title ?? tableKey;
            var oldRows = before.Rows(tableKey).ToDictionary(r => r.Id);
            var newRows = after.Rows(tableKey).ToDictionary(r => r.Id);

            foreach (var id in newRows.Keys.Except(oldRows.Keys))
            {
                changes.Add($"{title}: added row {id}");
            }
            foreach (var id in oldRows.Keys.Except(newRows.Keys))
            {
                changes.Add($"{title}: removed row {id}");
            }
            foreach (var id in newRows.Keys.Intersect(oldRows.Keys))
            {
                var o = oldRows[id];
                var n = newRows[id];
                foreach (var col in o.Cells.Keys.Union(n.Cells.Keys).Order(StringComparer.Ordinal))
                {
                    if (!string.Equals(o.Get(col).Trim(), n.Get(col).Trim(), StringComparison.Ordinal))
                    {
                        changes.Add($"{title}, row {id}, {col}: \"{Shorten(o.Get(col))}\" -> \"{Shorten(n.Get(col))}\"");
                    }
                }
            }
        }

        return changes;
    }

    private static string Shorten(string value)
    {
        var v = value.Trim().ReplaceLineEndings(" ");
        return v.Length <= 80 ? v : v[..77] + "...";
    }
}
