using ReqVeri.Domain.Brd;
using static ReqVeri.Domain.Brd.BrdTemplate;

namespace ReqVeri.Application.Tests;

/// <summary>Builds a BRD that satisfies the structural part of every gate, so each test can break exactly one thing.</summary>
public static class SampleBrd
{
    public static BrdDocument Complete()
    {
        var doc = BrdDocument.CreateFromTemplate();

        foreach (var field in AllFields)
        {
            doc.SetField(field.Key, $"Answer for {field.Label}");
        }
        doc.SetField(F.Objectives, "Staff create an invoice in under one minute by June 2027.");

        foreach (var row in doc.Rows(T.Budget))
        {
            row.Set(C.Estimate, "10,000 SAR");
            row.Set(C.Recurrence, "Recurring");
            row.Set(C.PaidBy, "Finance");
        }

        Add(doc, T.Glossary, (C.TermEn, "Order"), (C.Meaning, "A customer's request for products."));

        foreach (var row in doc.Rows(T.Roles))
        {
            row.Set(C.Who, "Someone");
            row.Set(C.Goals, "Goals");
            row.Set(C.CanDo, "Things");
            row.Set(C.CannotDo, "Other things");
            row.Set(C.Count, "10");
        }

        Add(doc, T.Requirements, (C.Requirement, "Customers can place orders"), (C.Why, "Revenue"), (C.Priority, "Must"), (C.RequestedBy, "Sales"));
        Add(doc, T.Requirements, (C.Requirement, "Monthly sales report"), (C.Why, "Planning"), (C.Priority, "Should"), (C.RequestedBy, "Finance"));
        Add(doc, T.Stories, (C.Role, "Customer"), (C.Action, "place an order"), (C.Benefit, "I get products"),
            (C.AcceptanceCriteria, "Order is saved and staff are notified within 1 minute"), (C.Requirement, "BR1"));

        Add(doc, T.Rules, (C.Rule, "Discounts apply only to orders over 500 SAR"), (C.AppliesTo, "Orders"), (C.Exceptions, "None"));
        Add(doc, T.Lifecycles, (C.Item, "Order"), (C.FromStatus, "Draft"), (C.ToStatus, "Submitted"), (C.Who, "Customer"),
            (C.Condition, "Cart is not empty"), (C.Next, "Staff are notified"));

        foreach (var row in doc.Rows(T.Information))
        {
            row.Set(C.Details, "Name, phone");
            row.Set(C.Access, "Staff");
            row.Set(C.Source, "Excel");
        }
        foreach (var row in doc.Rows(T.MasterData))
        {
            row.Set(C.Examples, "Examples");
            row.Set(C.MaintainedBy, "Admin");
            row.Set(C.Frequency, "Monthly");
        }

        Add(doc, T.Reports, (C.Name, "Sales report"), (C.Purpose, "Track sales"), (C.Users, "Managers"), (C.Frequency, "Monthly"),
            (C.Format, "Excel"), (C.Logic, "Sum of order totals"));
        Add(doc, T.Dashboards, (C.Name, "Sales overview"), (C.Purpose, "Monthly sales"), (C.Users, "Managers"), (C.Excel, "Yes"),
            (C.Pdf, "Yes"), (C.WhoMayDownload, "Managers, Admin"));
        foreach (var row in doc.Rows(T.Notifications))
        {
            row.Set(C.Who, "Staff");
            row.Set(C.Message, "New order received");
            row.Set(C.Channel, "Email");
        }

        Add(doc, T.Acceptance, (C.Requirement, "BR1"), (C.Verification, "Place a test order"), (C.Signer, "Sales manager"));
        foreach (var row in doc.Rows(T.Approvers))
        {
            row.Set(C.Approver, "Sara");
            row.Set(C.Role, "Business owner");
        }
        foreach (var row in doc.Rows(T.Attachments))
        {
            row.Set(C.Needed, "No");
        }

        Add(doc, T.Risks, (C.Item, "Payment provider approval"), (C.Type, "Dependency"), (C.Owner, "Finance"),
            (C.Impact, "No online payment"), (C.Mitigation, "Apply by March"));

        return doc;
    }

    public static BrdRow Add(BrdDocument doc, string table, params (string Column, string Value)[] cells)
    {
        var row = doc.AddRow(table);
        foreach (var (column, value) in cells)
        {
            row.Set(column, value);
        }
        return row;
    }
}
