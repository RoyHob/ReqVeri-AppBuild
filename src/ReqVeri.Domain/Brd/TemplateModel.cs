namespace ReqVeri.Domain.Brd;

public enum ColumnKind
{
    Text,
    LongText,
    Choice,
}

/// <param name="Optional">The column may stay empty; completeness checks skip it.</param>
public sealed record ColumnDef(string Key, string Label, ColumnKind Kind = ColumnKind.Text, IReadOnlyList<string>? Options = null, bool Optional = false);

public sealed record FieldDef(string Key, string Label, string? Help = null);

/// <param name="IdPrefix">Prefix for visible IDs such as BR or US; null for tables whose rows need no ID.</param>
/// <param name="SeedRows">Values for the first column of rows that every new BRD starts with.</param>
public sealed record TableDef(
    string Key,
    string Title,
    string? Help,
    string? IdPrefix,
    IReadOnlyList<ColumnDef> Columns,
    IReadOnlyList<string> SeedRows)
{
    public ColumnDef Column(string key) =>
        Columns.FirstOrDefault(c => c.Key == key) ?? throw new KeyNotFoundException($"Table '{Key}' has no column '{key}'.");
}

/// <summary>A titled group of questions inside a section, such as "Account Management".</summary>
public sealed record SectionPart(string? Title, string? Help, IReadOnlyList<FieldDef> Fields, IReadOnlyList<TableDef> Tables);

public sealed record SectionDef(int Number, string Title, string Guidance, IReadOnlyList<SectionPart> Parts)
{
    public IEnumerable<FieldDef> Fields => Parts.SelectMany(p => p.Fields);

    public IEnumerable<TableDef> Tables => Parts.SelectMany(p => p.Tables);
}
