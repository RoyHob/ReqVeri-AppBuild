using ReqVeri.Application.Gates;
using ReqVeri.Domain.Brd;
using static ReqVeri.Domain.Brd.BrdTemplate;

namespace ReqVeri.Application.Tests;

public class CompletenessCheckerTests
{
    private static readonly GateContext SignedOff = new(true, []);

    private static GateResult Gate(int number, BrdDocument doc, GateContext? ctx = null) =>
        CompletenessChecker.Evaluate(number, doc, ctx ?? SignedOff);

    private static void AssertFails(int number, BrdDocument doc, string expectedFinding)
    {
        var result = Gate(number, doc);
        Assert.Equal(GateStatus.Failed, result.Status);
        Assert.Contains(result.Findings, f => f.Contains(expectedFinding, StringComparison.Ordinal));
    }

    [Fact]
    public void There_are_22_gates_numbered_1_to_22()
    {
        Assert.Equal(Enumerable.Range(1, 22), CompletenessChecker.Gates.Select(g => g.Number));
    }

    [Fact]
    public void Complete_sample_passes_every_code_gate_and_waits_for_ai_on_the_rest()
    {
        var report = CompletenessChecker.Check(SampleBrd.Complete(), SignedOff);

        foreach (var r in report.Results)
        {
            var expected = r.Gate.Method == GateCheckMethod.Code ? GateStatus.Passed : GateStatus.AwaitingAiReview;
            Assert.True(expected == r.Status, $"Gate {r.Gate.Number}: expected {expected}, got {r.Status}. {string.Join(" ", r.Findings)}");
        }
    }

    [Fact]
    public void Awaiting_ai_review_does_not_count_as_passed()
    {
        var report = CompletenessChecker.Check(SampleBrd.Complete(), SignedOff);

        Assert.False(report.AllPassed);
        Assert.Equal(CompletenessChecker.Gates.Count(g => g.Method == GateCheckMethod.Code), report.PassedCount);
    }

    [Fact]
    public void Empty_document_passes_nothing_that_needs_answers()
    {
        var report = CompletenessChecker.Check(new BrdDocument());

        var passed = report.Results.Where(r => r.Passed).Select(r => r.Gate.Number).ToList();
        // Only gates with nothing to require on an empty BRD: dashboards (none listed), attachments (none promised),
        // and open questions (none open).
        Assert.Equal([13, 20, 21], passed);
    }

    [Fact]
    public void Gate1_fails_without_objectives()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.Objectives, "  ");
        AssertFails(1, doc, "Business objectives");
    }

    [Fact]
    public void Gate2_fails_when_a_budget_row_has_no_estimate()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Budget).First(r => r.Get(C.Item) == "Hosting").Set(C.Estimate, "");
        AssertFails(2, doc, "\"Hosting\": fill in Estimate");
    }

    [Fact]
    public void Gate3_fails_when_a_role_has_no_cannot_do()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Roles).First(r => r.Get(C.Role) == "Staff").Set(C.CannotDo, "");
        AssertFails(3, doc, "\"Staff\": fill in Cannot do");
    }

    [Fact]
    public void Gate3_fails_with_no_roles()
    {
        var doc = SampleBrd.Complete();
        doc.Tables[T.Roles].Clear();
        AssertFails(3, doc, "Add at least 1 row to \"Roles\"");
    }

    [Fact]
    public void Gate4_fails_when_deactivation_is_unanswered()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.Deactivation, "");
        AssertFails(4, doc, "Deactivating accounts");
    }

    [Fact]
    public void Gate5_fails_when_a_must_requirement_has_no_story()
    {
        var doc = SampleBrd.Complete();
        SampleBrd.Add(doc, T.Requirements, (C.Requirement, "Invoices"), (C.Why, "Tax"), (C.Priority, "Must"), (C.RequestedBy, "Finance"));
        AssertFails(5, doc, "BR3 is a Must requirement with no user story");
    }

    [Fact]
    public void Gate5_ignores_should_requirements_without_stories()
    {
        var doc = SampleBrd.Complete();
        Assert.Equal(GateStatus.Passed, Gate(5, doc).Status); // BR2 is Should and has no story.
    }

    [Fact]
    public void Gate5_flags_a_story_that_links_to_a_missing_requirement()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Stories)[0].Set(C.Requirement, "BR1, BR9");
        AssertFails(5, doc, "US1 links to BR9");
    }

    [Fact]
    public void Gate6_fails_when_a_story_has_no_acceptance_criteria()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Stories)[0].Set(C.AcceptanceCriteria, "");
        AssertFails(6, doc, "US1: fill in Acceptance criteria");
    }

    [Fact]
    public void Gate6_fails_when_a_story_uses_an_unknown_role()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Stories)[0].Set(C.Role, "Supplier");
        AssertFails(6, doc, "\"Supplier\" is not a role in section 2");
    }

    [Fact]
    public void Gate7_fails_without_rules()
    {
        var doc = SampleBrd.Complete();
        doc.Tables[T.Rules].Clear();
        AssertFails(7, doc, "Add at least 1 row to \"Business rules\"");
    }

    [Fact]
    public void Gate8_fails_when_a_transition_has_no_actor_or_an_unknown_one()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Lifecycles)[0].Set(C.Who, "Robot");
        AssertFails(8, doc, "\"Robot\" is not a role in section 2");

        doc.Rows(T.Lifecycles)[0].Set(C.Who, "");
        AssertFails(8, doc, "fill in Who can do it");
    }

    [Fact]
    public void Gate8_fails_without_cancellation_rules()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.Cancellations, "");
        AssertFails(8, doc, "Cancellations and reversals");
    }

    [Fact]
    public void Gate9_fails_when_information_has_no_source()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Information)[0].Set(C.Source, "");
        AssertFails(9, doc, "fill in Existing source");
    }

    [Fact]
    public void Gate10_fails_when_master_data_has_no_owner()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.MasterData)[0].Set(C.MaintainedBy, "");
        AssertFails(10, doc, "fill in Who maintains it");
    }

    [Fact]
    public void Gate11_fails_with_an_empty_glossary_and_does_not_require_arabic()
    {
        var doc = SampleBrd.Complete();
        Assert.Equal(GateStatus.AwaitingAiReview, Gate(11, doc).Status); // No Arabic term in the sample.

        doc.Tables[T.Glossary].Clear();
        AssertFails(11, doc, "Add at least 1 row to \"Glossary\"");
    }

    [Fact]
    public void Gate12_fails_when_there_are_no_reports_or_notifications()
    {
        var doc = SampleBrd.Complete();
        doc.Tables[T.Reports].Clear();
        doc.Tables[T.Notifications].Clear();
        AssertFails(12, doc, "at least one report, document, or notification");
    }

    [Fact]
    public void Gate12_fails_when_a_notification_has_no_channel()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Notifications)[0].Set(C.Channel, "");
        AssertFails(12, doc, "fill in Channel");
    }

    [Fact]
    public void Gate13_fails_when_download_rights_are_missing()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Dashboards)[0].Set(C.WhoMayDownload, "");
        AssertFails(13, doc, "DB1: fill in Who may download");
    }

    [Fact]
    public void Gate13_requires_download_rules_only_when_dashboards_exist()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.PdfLayout, "");
        AssertFails(13, doc, "PDF layout");

        doc.Tables[T.Dashboards].Clear();
        Assert.Equal(GateStatus.Passed, Gate(13, doc).Status);
    }

    [Fact]
    public void Gate14_fails_without_accessibility_needs()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.Accessibility, "");
        AssertFails(14, doc, "Accessibility needs");
    }

    [Theory]
    [InlineData(F.Hosting, "Hosting and IT policy")]
    [InlineData(F.Deadline, "Deadline")]
    [InlineData(F.Budget, "Total budget")]
    public void Gate15_fails_without_each_constraint(string key, string label)
    {
        var doc = SampleBrd.Complete();
        doc.SetField(key, "");
        AssertFails(15, doc, label);
    }

    [Theory]
    [InlineData(F.Downtime, "Acceptable downtime")]
    [InlineData(F.Calendar, "Date format and calendar")]
    [InlineData(F.DataLocation, "Data hosting location")]
    public void Gate16_fails_without_scale_localization_or_regulatory_answers(string key, string label)
    {
        var doc = SampleBrd.Complete();
        doc.SetField(key, "");
        AssertFails(16, doc, label);
    }

    [Fact]
    public void Gate17_fails_when_a_risk_has_no_owner()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Risks)[0].Set(C.Owner, "");
        AssertFails(17, doc, "fill in Owner");
    }

    [Theory]
    [InlineData(F.UatPass, "Pass criteria")]
    [InlineData(F.Rollback, "Rollback plan")]
    [InlineData(F.ResponseTimes, "Response and fix times")]
    public void Gate18_fails_without_uat_rollout_or_support_answers(string key, string label)
    {
        var doc = SampleBrd.Complete();
        doc.SetField(key, "");
        AssertFails(18, doc, label);
    }

    [Fact]
    public void Gate19_fails_without_change_control_or_named_approver()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.ChangeControl, "");
        AssertFails(19, doc, "Changing an approved requirement");

        doc = SampleBrd.Complete();
        doc.Rows(T.Approvers)[0].Set(C.Approver, "");
        AssertFails(19, doc, "fill in Approver");
    }

    [Fact]
    public void Gate19_does_not_require_a_date_before_sign_off()
    {
        var doc = SampleBrd.Complete();
        Assert.All(doc.Rows(T.Approvers), r => Assert.Equal("", r.Get(C.Date)));
        Assert.Equal(GateStatus.Passed, Gate(19, doc).Status);
    }

    [Fact]
    public void Gate20_cannot_pass_while_a_promised_attachment_is_missing()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Attachments)[0].Set(C.Needed, "Yes");

        var result = Gate(20, doc);
        Assert.Equal(GateStatus.NotYetAvailable, result.Status);
        Assert.False(result.Passed);

        var received = new GateContext(true, [doc.Rows(T.Attachments)[0].Get(C.Item)]);
        Assert.Equal(GateStatus.Passed, Gate(20, doc, received).Status);
    }

    [Fact]
    public void Gate20_fails_when_an_attachment_is_undecided()
    {
        var doc = SampleBrd.Complete();
        doc.Rows(T.Attachments)[0].Set(C.Needed, "");
        AssertFails(20, doc, "Say whether you will provide");
    }

    [Fact]
    public void Gate21_fails_when_an_open_question_affects_a_must_requirement()
    {
        var doc = SampleBrd.Complete();
        SampleBrd.Add(doc, T.OpenQuestions, (C.Question, "Which payment provider?"), (C.RelatedTo, "br1"), (C.Status, "Open"));
        AssertFails(21, doc, "Q1 is still open and affects Must requirement BR1");
    }

    [Fact]
    public void Gate21_passes_when_the_question_only_affects_a_should_requirement_or_is_answered()
    {
        var doc = SampleBrd.Complete();
        var q = SampleBrd.Add(doc, T.OpenQuestions, (C.Question, "Which format?"), (C.RelatedTo, "BR2"), (C.Status, "Open"));
        Assert.Equal(GateStatus.Passed, Gate(21, doc).Status);

        q.Set(C.RelatedTo, "BR1");
        q.Set(C.Status, "Answered");
        q.Set(C.Answer, "Excel");
        Assert.Equal(GateStatus.Passed, Gate(21, doc).Status);

        q.Set(C.Answer, "");
        AssertFails(21, doc, "marked answered but has no answer");
    }

    [Fact]
    public void Gate22_needs_the_business_owner_sign_off()
    {
        var doc = SampleBrd.Complete();
        Assert.Equal(GateStatus.Failed, Gate(22, doc, GateContext.Empty).Status);
        Assert.Equal(GateStatus.Passed, Gate(22, doc, SignedOff).Status);
    }

    [Fact]
    public void Unknown_and_you_decide_count_as_answers_and_are_listed_as_assumptions()
    {
        var doc = SampleBrd.Complete();
        doc.SetField(F.Hosting, "you decide");
        doc.SetField(F.Fonts, "Unknown.");

        var report = CompletenessChecker.Check(doc, SignedOff);

        Assert.Equal(GateStatus.Passed, report.Results.Single(r => r.Gate.Number == 15).Status);
        Assert.Contains(report.Assumptions, a => a.Section == 11 && a.Where == "Hosting and IT policy");
        Assert.Contains(report.Assumptions, a => a.Section == 10 && a.Where == "Fonts");
    }

    [Fact]
    public void Completely_empty_rows_are_ignored()
    {
        var doc = SampleBrd.Complete();
        doc.AddRow(T.Risks);
        doc.AddRow(T.Stories);
        Assert.Equal(GateStatus.Passed, Gate(17, doc).Status);
        Assert.Equal(GateStatus.AwaitingAiReview, Gate(6, doc).Status);
    }
}
