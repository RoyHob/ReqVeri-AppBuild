using ReqVeri.Domain.Brd;

namespace ReqVeri.Domain.Tests;

public class BrdTemplateTests
{
    [Fact]
    public void Template_has_sections_1_to_14_in_order()
    {
        Assert.Equal(Enumerable.Range(1, 14), BrdTemplate.Sections.Select(s => s.Number));
    }

    [Fact]
    public void Field_keys_are_unique_and_start_with_their_section_number()
    {
        foreach (var section in BrdTemplate.Sections)
        {
            Assert.All(section.Fields, f => Assert.StartsWith($"{section.Number}.", f.Key));
        }
        var keys = BrdTemplate.AllFields.Select(f => f.Key).ToList();
        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Fact]
    public void Table_keys_and_column_keys_are_unique()
    {
        var tables = BrdTemplate.AllTables.ToList();
        Assert.Equal(tables.Count, tables.Select(t => t.Key).Distinct().Count());
        Assert.All(tables, t => Assert.Equal(t.Columns.Count, t.Columns.Select(c => c.Key).Distinct().Count()));
    }

    [Fact]
    public void Choice_columns_have_options()
    {
        var choices = BrdTemplate.AllTables.SelectMany(t => t.Columns).Where(c => c.Kind == ColumnKind.Choice);
        Assert.All(choices, c => Assert.NotEmpty(c.Options!));
    }

    [Fact]
    public void Every_key_constant_exists_in_the_template()
    {
        var fieldKeys = typeof(BrdTemplate.F).GetFields().Select(f => (string)f.GetValue(null)!);
        Assert.All(fieldKeys, k => Assert.NotNull(BrdTemplate.FindField(k)));

        var tableKeys = typeof(BrdTemplate.T).GetFields().Select(f => (string)f.GetValue(null)!);
        Assert.All(tableKeys, k => Assert.NotNull(BrdTemplate.FindTable(k)));
    }

    [Fact]
    public void Every_template_field_has_a_key_constant()
    {
        var constants = typeof(BrdTemplate.F).GetFields().Select(f => (string)f.GetValue(null)!).ToHashSet();
        Assert.All(BrdTemplate.AllFields, f => Assert.Contains(f.Key, constants));
    }
}

public class BrdDocumentTests
{
    [Fact]
    public void New_document_starts_with_the_template_seed_rows()
    {
        var doc = BrdDocument.CreateFromTemplate();

        Assert.Equal(["Admin", "Staff", "Customer"], doc.Rows(BrdTemplate.T.Roles).Select(r => r.Get(BrdTemplate.C.Role)));
        Assert.Equal(6, doc.Rows(BrdTemplate.T.Budget).Count);
        Assert.Empty(doc.Rows(BrdTemplate.T.Requirements));
    }

    [Fact]
    public void Rows_with_a_prefix_get_sequential_ids_that_are_never_reused()
    {
        var doc = new BrdDocument();
        var br1 = doc.AddRow(BrdTemplate.T.Requirements);
        var br2 = doc.AddRow(BrdTemplate.T.Requirements);
        doc.RemoveRow(BrdTemplate.T.Requirements, br1.Id);
        var next = doc.AddRow(BrdTemplate.T.Requirements);

        Assert.Equal("BR1", br1.Id);
        Assert.Equal("BR2", br2.Id);
        Assert.Equal("BR3", next.Id);
    }

    [Fact]
    public void Clone_is_independent()
    {
        var doc = BrdDocument.CreateFromTemplate();
        var copy = doc.Clone();
        copy.SetField(BrdTemplate.F.AppName, "Changed");
        copy.Rows(BrdTemplate.T.Roles)[0].Set(BrdTemplate.C.Who, "Changed");

        Assert.Equal("", doc.GetField(BrdTemplate.F.AppName));
        Assert.Equal("", doc.Rows(BrdTemplate.T.Roles)[0].Get(BrdTemplate.C.Who));
    }

    [Theory]
    [InlineData("unknown", true)]
    [InlineData("You decide.", true)]
    [InlineData(" UNKNOWN ", true)]
    [InlineData("unknown yet, ask finance", false)]
    [InlineData("", false)]
    public void Assumption_words_are_recognised(string value, bool expected)
    {
        Assert.Equal(expected, Answers.IsAssumption(value));
    }
}
