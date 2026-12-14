namespace ReqVeri.Domain.Brd;

/// <summary>
/// The answers a client gives to the business requirements template.
/// Single-value questions live in <see cref="Fields"/>, keyed by <see cref="FieldDef.Key"/>.
/// Tables live in <see cref="Tables"/>, keyed by <see cref="TableDef.Key"/>.
/// The template (<see cref="BrdTemplate"/>) defines which keys exist.
/// </summary>
public sealed class BrdDocument
{
    public Dictionary<string, string> Fields { get; set; } = new(StringComparer.Ordinal);

    public Dictionary<string, List<BrdRow>> Tables { get; set; } = new(StringComparer.Ordinal);

    /// <summary>A new document with the template's default rows (for example the standard budget items).</summary>
    public static BrdDocument CreateFromTemplate()
    {
        var doc = new BrdDocument();
        foreach (var table in BrdTemplate.AllTables)
        {
            foreach (var seed in table.SeedRows)
            {
                var row = doc.AddRow(table.Key);
                row.Cells[table.Columns[0].Key] = seed;
            }
        }
        return doc;
    }

    public string GetField(string key) => Fields.TryGetValue(key, out var value) ? value : string.Empty;

    public void SetField(string key, string? value) => Fields[key] = value ?? string.Empty;

    public IReadOnlyList<BrdRow> Rows(string tableKey) =>
        Tables.TryGetValue(tableKey, out var rows) ? rows : [];

    /// <summary>Adds a row; tables with an ID prefix (BR, US, R...) get the next free ID.</summary>
    public BrdRow AddRow(string tableKey)
    {
        var table = BrdTemplate.FindTable(tableKey)
            ?? throw new ArgumentException($"Unknown table '{tableKey}'.", nameof(tableKey));

        if (!Tables.TryGetValue(tableKey, out var rows))
        {
            rows = [];
            Tables[tableKey] = rows;
        }

        var row = new BrdRow { Id = NextId(table, rows) };
        rows.Add(row);
        return row;
    }

    public bool RemoveRow(string tableKey, string rowId) =>
        Tables.TryGetValue(tableKey, out var rows) && rows.RemoveAll(r => r.Id == rowId) > 0;

    public BrdDocument Clone()
    {
        var copy = new BrdDocument { Fields = new Dictionary<string, string>(Fields, StringComparer.Ordinal) };
        foreach (var (key, rows) in Tables)
        {
            copy.Tables[key] = rows.Select(r => r.Clone()).ToList();
        }
        return copy;
    }

    private static string NextId(TableDef table, List<BrdRow> rows)
    {
        if (table.IdPrefix is null)
        {
            return Guid.NewGuid().ToString("N")[..8];
        }

        var max = 0;
        foreach (var row in rows)
        {
            if (row.Id.StartsWith(table.IdPrefix, StringComparison.Ordinal)
                && int.TryParse(row.Id.AsSpan(table.IdPrefix.Length), out var n)
                && n > max)
            {
                max = n;
            }
        }
        return $"{table.IdPrefix}{max + 1}";
    }
}

public sealed class BrdRow
{
    public string Id { get; set; } = string.Empty;

    public Dictionary<string, string> Cells { get; set; } = new(StringComparer.Ordinal);

    public string Get(string columnKey) => Cells.TryGetValue(columnKey, out var value) ? value : string.Empty;

    public void Set(string columnKey, string? value) => Cells[columnKey] = value ?? string.Empty;

    public BrdRow Clone() => new() { Id = Id, Cells = new Dictionary<string, string>(Cells, StringComparer.Ordinal) };
}
