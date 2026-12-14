namespace ReqVeri.Domain.Brd;

/// <summary>
/// Part 1 of the Application Requirements Template (sections 1 to 14), as data.
/// The UI renders forms from it and the completeness gates read answers by these keys.
/// </summary>
public static class BrdTemplate
{
    public static class Choices
    {
        public static readonly IReadOnlyList<string> Priority = ["Must", "Should", "Could"];
        public static readonly IReadOnlyList<string> YesNo = ["Yes", "No"];
        public static readonly IReadOnlyList<string> Recurrence = ["One-time", "Recurring"];
        public static readonly IReadOnlyList<string> Channel = ["Email", "SMS", "WhatsApp", "In-app"];
        public static readonly IReadOnlyList<string> QuestionStatus = ["Open", "Answered"];
        public static readonly IReadOnlyList<string> RiskType = ["Dependency", "Risk"];
    }

    /// <summary>Field keys (single answers).</summary>
    public static class F
    {
        public const string AppName = "1.appName";
        public const string Description = "1.description";
        public const string Problem = "1.problem";
        public const string Objectives = "1.objectives";
        public const string Owner = "1.owner";
        public const string Deadline = "1.deadline";
        public const string Budget = "1.budget";

        public const string AccountCreation = "2.accountCreation";
        public const string Onboarding = "2.onboarding";
        public const string PasswordReset = "2.passwordReset";
        public const string Deactivation = "2.deactivation";
        public const string MultipleRoles = "2.multipleRoles";

        public const string CurrentProcess = "3.today";
        public const string PainPoints = "3.painPoints";
        public const string DesiredProcess = "3.desired";

        public const string OutOfScope = "4.outOfScope";

        public const string FinalStatuses = "6.finalStatuses";
        public const string Cancellations = "6.cancellations";

        public const string ImportData = "7.importData";
        public const string Volume = "7.volume";
        public const string Retention = "7.retention";
        public const string AdminScreens = "7.adminScreens";

        public const string DownloadFilters = "8.filters";
        public const string ExcelContents = "8.excelContents";
        public const string PdfLayout = "8.pdfLayout";
        public const string SensitiveData = "8.sensitive";
        public const string DownloadRecord = "8.downloadRecord";

        public const string Experience = "10.experience";
        public const string LookAndFeel = "10.lookAndFeel";
        public const string ReferenceApps = "10.references";
        public const string KeyScreens = "10.keyScreens";
        public const string EaseOfUse = "10.easeOfUse";
        public const string UiDevices = "10.devices";
        public const string UiLanguages = "10.languages";
        public const string Accessibility = "10.accessibility";
        public const string Sketches = "10.sketches";
        public const string Inspiration = "10.inspiration";
        public const string CompanyName = "10.companyName";
        public const string LogoPlacement = "10.logoPlacement";
        public const string BrandColors = "10.brandColors";
        public const string Fonts = "10.fonts";
        public const string LogoRules = "10.logoRules";
        public const string BrandFiles = "10.brandFiles";

        public const string Languages = "11.languages";
        public const string Branding = "11.branding";
        public const string Platforms = "11.platforms";
        public const string PreferredTech = "11.preferredTech";
        public const string Hosting = "11.hosting";
        public const string Integrations = "11.integrations";
        public const string Security = "11.security";

        public const string UserCount = "11.userCount";
        public const string BusyPeriods = "11.busyPeriods";
        public const string WorkingHours = "11.workingHours";
        public const string Downtime = "11.downtime";
        public const string Growth = "11.growth";
        public const string Dynamic = "11.dynamic";

        public const string Currency = "11.currency";
        public const string Tax = "11.tax";
        public const string Calendar = "11.calendar";
        public const string Numerals = "11.numerals";
        public const string DocumentFormats = "11.documentFormats";

        public const string LegalRequirements = "11.legal";
        public const string DataLocation = "11.dataLocation";
        public const string DataOwnership = "11.dataOwnership";
        public const string DataRetention = "11.dataRetention";
        public const string AuditRecords = "11.auditRecords";

        public const string UatWho = "12.uatWho";
        public const string UatData = "12.uatData";
        public const string UatPeriod = "12.uatPeriod";
        public const string UatPass = "12.uatPass";
        public const string UatSignOff = "12.uatSignOff";

        public const string GoLive = "12.goLive";
        public const string ParallelRunning = "12.parallel";
        public const string LaunchData = "12.launchData";
        public const string Training = "12.training";
        public const string Adoption = "12.adoption";
        public const string Rollback = "12.rollback";

        public const string SupportWho = "12.supportWho";
        public const string IssueReporting = "12.issueReporting";
        public const string ResponseTimes = "12.responseTimes";
        public const string MaintenanceWindows = "12.maintenance";
        public const string FutureChanges = "12.futureChanges";

        public const string ChangeControl = "12.changeControl";
    }

    /// <summary>Table keys and their column keys.</summary>
    public static class T
    {
        public const string Budget = "budget";
        public const string Glossary = "glossary";
        public const string Roles = "roles";
        public const string Requirements = "requirements";
        public const string Stories = "stories";
        public const string Rules = "rules";
        public const string Lifecycles = "lifecycles";
        public const string Information = "information";
        public const string MasterData = "masterData";
        public const string Reports = "reports";
        public const string Dashboards = "dashboards";
        public const string Notifications = "notifications";
        public const string Acceptance = "acceptance";
        public const string Approvers = "approvers";
        public const string Attachments = "attachments";
        public const string OpenQuestions = "openQuestions";
        public const string Risks = "risks";
    }

    /// <summary>Column keys shared across tables.</summary>
    public static class C
    {
        public const string Item = "item";
        public const string Estimate = "estimate";
        public const string Recurrence = "recurrence";
        public const string PaidBy = "paidBy";
        public const string TermEn = "termEn";
        public const string TermAr = "termAr";
        public const string Meaning = "meaning";
        public const string Role = "role";
        public const string Who = "who";
        public const string Goals = "goals";
        public const string CanDo = "canDo";
        public const string CannotDo = "cannotDo";
        public const string Count = "count";
        public const string Requirement = "requirement";
        public const string Why = "why";
        public const string Priority = "priority";
        public const string RequestedBy = "requestedBy";
        public const string Action = "action";
        public const string Benefit = "benefit";
        public const string AcceptanceCriteria = "acceptance";
        public const string Rule = "rule";
        public const string AppliesTo = "appliesTo";
        public const string Exceptions = "exceptions";
        public const string FromStatus = "from";
        public const string ToStatus = "to";
        public const string Condition = "condition";
        public const string Next = "next";
        public const string Details = "details";
        public const string Access = "access";
        public const string Source = "source";
        public const string Examples = "examples";
        public const string MaintainedBy = "maintainedBy";
        public const string Frequency = "frequency";
        public const string Name = "name";
        public const string Purpose = "purpose";
        public const string Users = "users";
        public const string Format = "format";
        public const string Logic = "logic";
        public const string Excel = "excel";
        public const string Pdf = "pdf";
        public const string WhoMayDownload = "whoMayDownload";
        public const string Event = "event";
        public const string Message = "message";
        public const string Channel = "channel";
        public const string Verification = "verification";
        public const string Signer = "signer";
        public const string Approver = "approver";
        public const string Approves = "approves";
        public const string Date = "date";
        public const string Needed = "needed";
        public const string Notes = "notes";
        public const string Question = "question";
        public const string RelatedTo = "relatedTo";
        public const string Status = "status";
        public const string Answer = "answer";
        public const string Type = "type";
        public const string Owner = "owner";
        public const string Impact = "impact";
        public const string Mitigation = "mitigation";
    }

    public static IReadOnlyList<SectionDef> Sections { get; } = BuildSections();

    public static IEnumerable<TableDef> AllTables => Sections.SelectMany(s => s.Tables);

    public static IEnumerable<FieldDef> AllFields => Sections.SelectMany(s => s.Fields);

    public static SectionDef? FindSection(int number) => Sections.FirstOrDefault(s => s.Number == number);

    public static TableDef? FindTable(string key) => AllTables.FirstOrDefault(t => t.Key == key);

    public static FieldDef? FindField(string key) => AllFields.FirstOrDefault(f => f.Key == key);

    /// <summary>Fields in a section that the client must answer (all of them, for now).</summary>
    public static IEnumerable<string> FieldKeys(int sectionNumber, string? partTitle = null) =>
        (FindSection(sectionNumber)?.Parts ?? [])
            .Where(p => partTitle is null || p.Title == partTitle)
            .SelectMany(p => p.Fields)
            .Select(f => f.Key);

    private static FieldDef Fd(string key, string label, string? help = null) => new(key, label, help);

    private static ColumnDef Col(string key, string label) => new(key, label);

    private static ColumnDef Opt(string key, string label) => new(key, label, Optional: true);

    private static ColumnDef Long(string key, string label) => new(key, label, ColumnKind.LongText);

    private static ColumnDef Pick(string key, string label, IReadOnlyList<string> options) => new(key, label, ColumnKind.Choice, options);

    private static TableDef Tbl(string key, string title, string? help, string? idPrefix, ColumnDef[] columns, params string[] seedRows) =>
        new(key, title, help, idPrefix, columns, seedRows);

    private static SectionPart Part(string? title, string? help, FieldDef[]? fields = null, TableDef[]? tables = null) =>
        new(title, help, fields ?? [], tables ?? []);

    private static List<SectionDef> BuildSections() =>
    [
        new(1, "Business Overview", "What the app is for and what it must achieve, without technology words.",
        [
            Part(null, null,
            [
                Fd(F.AppName, "App name"),
                Fd(F.Description, "Description", "What does the app do, in 2-3 sentences, without technology words?"),
                Fd(F.Problem, "Problem or opportunity"),
                Fd(F.Objectives, "Business objectives", "Measurable results. Example: staff create an invoice in under one minute."),
                Fd(F.Owner, "Business owner / decision maker"),
                Fd(F.Deadline, "Deadline"),
                Fd(F.Budget, "Total budget"),
            ]),
            Part("Budget Detail", null, tables:
            [
                Tbl(T.Budget, "Budget detail", null, null,
                [
                    Col(C.Item, "Cost item"), Col(C.Estimate, "Estimate"),
                    Pick(C.Recurrence, "One-time or recurring", Choices.Recurrence), Col(C.PaidBy, "Paid by"),
                ],
                "Development", "Hosting", "SMS, email, or WhatsApp provider", "Payment gateway fees",
                "Licenses and third-party services", "Maintenance and support"),
            ]),
            Part("Glossary", "Business terms as your team uses them, so the application uses the same words.", tables:
            [
                Tbl(T.Glossary, "Glossary", null, null,
                    [Col(C.TermEn, "Term (English)"), Opt(C.TermAr, "Term (Arabic)"), Long(C.Meaning, "Meaning")]),
            ]),
        ]),

        new(2, "Stakeholders and Users", "Every kind of user, what they need, and what they may and may not do.",
        [
            Part(null, "Add or remove rows as needed.", tables:
            [
                Tbl(T.Roles, "Roles", null, null,
                [
                    Col(C.Role, "Role"), Col(C.Who, "Who they are"), Long(C.Goals, "Goals"),
                    Long(C.CanDo, "Can do"), Long(C.CannotDo, "Cannot do"), Col(C.Count, "Approx. number"),
                ],
                "Admin", "Staff", "Customer"),
            ]),
            Part("Account Management", null,
            [
                Fd(F.AccountCreation, "Who creates user accounts", "Admin only, self-registration, or imported from a company directory."),
                Fd(F.Onboarding, "How people are onboarded", "Invitation email, approval step, default role."),
                Fd(F.PasswordReset, "Password reset and access recovery", "Who can reset, and how identity is checked."),
                Fd(F.Deactivation, "Deactivating accounts", "Who can do it, and what happens to the person's records and open tasks."),
                Fd(F.MultipleRoles, "Multiple roles or branches", "Can one person hold several roles, or work across branches or departments?"),
            ]),
        ]),

        new(3, "Current Process and Pain Points", "How the work is done today and what should change.",
        [
            Part(null, null,
            [
                Fd(F.CurrentProcess, "How it is done today", "Tools, paper, Excel, and the people involved."),
                Fd(F.PainPoints, "Pain points", "What is slow, error-prone, or costly?"),
                Fd(F.DesiredProcess, "Desired process", "Describe the ideal flow step by step, from the business point of view."),
            ]),
        ]),

        new(4, "Business Requirements", "One row per business need. Say WHAT is needed and WHY, not how it is built.",
        [
            Part(null, null,
            [
                Fd(F.OutOfScope, "Out of scope", "Things the app must NOT do, to avoid surprises."),
            ],
            [
                Tbl(T.Requirements, "Business requirements", null, "BR",
                [
                    Long(C.Requirement, "Requirement"), Long(C.Why, "Why it matters"),
                    Pick(C.Priority, "Priority", Choices.Priority), Col(C.RequestedBy, "Requested by"),
                ]),
            ]),
        ]),

        new(5, "User Stories", "One story per thing a user needs to do: 'As a [role], I want to [action], so that [benefit].' Link each story to a business requirement.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Stories, "User stories", "Requirement: the BR ID(s) this story serves, for example BR1.", "US",
                [
                    Col(C.Role, "As a (role)"), Long(C.Action, "I want to"), Long(C.Benefit, "So that"),
                    Long(C.AcceptanceCriteria, "Acceptance criteria"), Col(C.Requirement, "Requirement"),
                ]),
            ]),
        ]),

        new(6, "Business Rules", "Every rule the business enforces: limits, approvals, calculations, exceptions.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Rules, "Business rules", null, "R",
                    [Long(C.Rule, "Rule"), Col(C.AppliesTo, "Applies to"), Long(C.Exceptions, "Exceptions")]),
            ]),
            Part("Status Lifecycles", "For every key item (order, invoice, request, ticket), list its statuses and who may move it from one to the next.",
            [
                Fd(F.FinalStatuses, "Final statuses and reopening", "Which statuses end the item, and who can reopen it?"),
                Fd(F.Cancellations, "Cancellations and reversals", "What can be undone, by whom, and until when?"),
            ],
            [
                Tbl(T.Lifecycles, "Status lifecycles", "Who can do it: a role from section 2.", null,
                [
                    Col(C.Item, "Item"), Col(C.FromStatus, "From status"), Col(C.ToStatus, "To status"),
                    Col(C.Who, "Who can do it"), Long(C.Condition, "Condition or rule"), Long(C.Next, "What happens next"),
                ]),
            ]),
        ]),

        new(7, "Information the Business Needs", "What the business must record and look up, in business terms.",
        [
            Part(null, null,
            [
                Fd(F.ImportData, "Existing data to import", "Describe the files to import, or write 'none'."),
                Fd(F.Volume, "Approximate volume", "Records now and expected growth."),
                Fd(F.Retention, "How long data must be kept"),
            ],
            [
                Tbl(T.Information, "Information", null, null,
                [
                    Col(C.Item, "Information"), Long(C.Details, "Details to capture"),
                    Col(C.Access, "Who sees / edits"), Col(C.Source, "Existing source (Excel, paper, system)"),
                ],
                "Customers"),
            ]),
            Part("Admin and Master Data", "Lists and settings the business must maintain without a developer.",
            [
                Fd(F.AdminScreens, "Admin screens expected", "Settings, user management, audit log, report access."),
            ],
            [
                Tbl(T.MasterData, "Admin and master data", null, null,
                [
                    Col(C.Item, "Item to maintain"), Col(C.Examples, "Examples"),
                    Col(C.MaintainedBy, "Who maintains it"), Col(C.Frequency, "How often it changes"),
                ],
                "Categories", "Prices and discounts", "Branches or departments", "Approval limits"),
            ]),
        ]),

        new(8, "Reports and Documents", "Every report, document, and dashboard, and who may download what.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Reports, "Reports and documents", null, null,
                [
                    Col(C.Name, "Report or document"), Long(C.Purpose, "Purpose"), Col(C.Users, "Who uses it"),
                    Col(C.Frequency, "How often"), Col(C.Format, "Format (screen / PDF / Excel)"), Long(C.Logic, "Calculation or logic"),
                ]),
            ]),
            Part("Dashboards and Exports", "List every dashboard the app needs, and say which can be downloaded, in which format, and by whom.",
            [
                Fd(F.DownloadFilters, "Filters in the download", "Does the file use the filters and date range the user selected?"),
                Fd(F.ExcelContents, "Excel contents", "Raw data, summary figures, or both; one sheet or several."),
                Fd(F.PdfLayout, "PDF layout", "Charts and tables as shown on screen, page size, header with logo and date."),
                Fd(F.SensitiveData, "Sensitive data", "Fields that must be hidden or masked in downloads."),
                Fd(F.DownloadRecord, "Download record", "Should the app record who downloaded what and when?"),
            ],
            [
                Tbl(T.Dashboards, "Dashboards", null, "DB",
                [
                    Col(C.Name, "Dashboard"), Long(C.Purpose, "Purpose and key figures"), Col(C.Users, "Who sees it"),
                    Pick(C.Excel, "Excel download", Choices.YesNo), Pick(C.Pdf, "PDF download", Choices.YesNo),
                    Col(C.WhoMayDownload, "Who may download"),
                ]),
            ]),
        ]),

        new(9, "Notifications and Communications", "Who is told what, when, and through which channel.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Notifications, "Notifications", null, null,
                [
                    Col(C.Event, "Event"), Col(C.Who, "Who is told"), Long(C.Message, "Message"),
                    Pick(C.Channel, "Channel", Choices.Channel),
                ],
                "Order placed"),
            ]),
        ]),

        new(10, "UI/UX Expectations", "How the app should look, feel, and be used, in the users' terms.",
        [
            Part(null, null,
            [
                Fd(F.Experience, "Users' experience level", "Technical or non-technical? Is training expected?"),
                Fd(F.LookAndFeel, "Look and feel", "Modern, minimal, corporate, playful. Colors, logo, brand guidelines."),
                Fd(F.ReferenceApps, "Reference apps and screenshots", "Apps or screens you like, and what you like about them."),
                Fd(F.KeyScreens, "Key screens the business expects", "Dashboard, forms, lists, reports. One line each."),
                Fd(F.EaseOfUse, "Ease-of-use goals", "Example: a new user completes an order in under 3 minutes without help."),
                Fd(F.UiDevices, "Devices and screen sizes", "Phone, tablet, desktop, and where each role mainly works."),
                Fd(F.UiLanguages, "Languages and direction", "Arabic, English, right-to-left layout."),
                Fd(F.Accessibility, "Accessibility needs", "Large text, color contrast, screen readers, slow connections."),
                Fd(F.Sketches, "Sketches or wireframes", "Describe what you have; uploads arrive in a later release."),
                Fd(F.Inspiration, "Inspiration documents", "Screenshots, mockups, brand guides, competitor apps, or design files."),
            ]),
            Part("Company Logo and Brand Assets", null,
            [
                Fd(F.CompanyName, "Company name as it should appear", "Arabic and English spelling."),
                Fd(F.LogoPlacement, "Where the logo appears", "Login screen, header, reports and PDF invoices, emails, browser tab icon, app icon."),
                Fd(F.BrandColors, "Brand colors", "Hex codes, or 'see brand guide'."),
                Fd(F.Fonts, "Fonts", "Brand fonts for Arabic and Latin text, or 'you decide'."),
                Fd(F.LogoRules, "Usage rules", "Minimum size, clear space, backgrounds it must not be placed on."),
                Fd(F.BrandFiles, "Brand files you will provide", "Full-color logo, logo for dark backgrounds, icon, Arabic and English versions, brand guidelines."),
            ]),
        ]),

        new(11, "Constraints and Preferences", "Limits the solution must respect: platforms, hosting, scale, localization, and regulation.",
        [
            Part(null, null,
            [
                Fd(F.Languages, "Languages", "For example Arabic and English, with right-to-left layout."),
                Fd(F.Branding, "Branding and design references", "Logo, colors, screenshots, or apps you like."),
                Fd(F.Platforms, "Devices and platforms", "Web, iOS, Android, desktop. Mostly phone or mostly desktop?"),
                Fd(F.PreferredTech, "Preferred technology or existing systems", "Or 'you decide'."),
                Fd(F.Hosting, "Hosting and IT policy", "Where it must run, any company rules."),
                Fd(F.Integrations, "Systems it must connect to", "Payment, SMS, email, maps, ERP."),
                Fd(F.Security, "Security and privacy needs", "Login method, sensitive data, audit trail, backups, legal requirements."),
            ]),
            Part("Scale and Availability", null,
            [
                Fd(F.UserCount, "Number of users", "Total, and at the same time at peak."),
                Fd(F.BusyPeriods, "Busy periods", "Days, hours, or seasons with peak use."),
                Fd(F.WorkingHours, "Working hours and time zone"),
                Fd(F.Downtime, "Acceptable downtime", "Example: none during working hours, maintenance at night."),
                Fd(F.Growth, "Expected growth in 3 years"),
                Fd(F.Dynamic, "What you expect to change or grow", "Roles, fields, statuses, rules, dashboards, and workflows the business must be able to change through settings."),
            ]),
            Part("Localization", null,
            [
                Fd(F.Currency, "Currency and rounding", "Currencies used and number of decimals."),
                Fd(F.Tax, "Tax", "Rate, how it appears on documents, tax-inclusive or tax-exclusive prices."),
                Fd(F.Calendar, "Date format and calendar", "Gregorian, Hijri, or both."),
                Fd(F.Numerals, "Numbers", "Arabic or Latin numerals, thousand separators."),
                Fd(F.DocumentFormats, "Document formats", "Invoice numbering, paper size, headers, language on printed documents."),
            ]),
            Part("Regulatory and Data Rules", null,
            [
                Fd(F.LegalRequirements, "Legal requirements", "E-invoicing, tax reporting, labour, health, or financial rules that apply in your country."),
                Fd(F.DataLocation, "Data hosting location", "Must data stay in a specific country?"),
                Fd(F.DataOwnership, "Data ownership and access", "Who owns the data, who may export it, and who may see personal data."),
                Fd(F.DataRetention, "Retention and deletion", "How long records are kept, and what must be deleted on request."),
                Fd(F.AuditRecords, "Audit records", "What regulators or auditors may ask to see."),
            ]),
        ]),

        new(12, "Acceptance", "How the business will verify, launch, support, and approve the app.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Acceptance, "Acceptance", "Requirement: a BR ID.", null,
                    [Col(C.Requirement, "Requirement"), Long(C.Verification, "How the business will verify it"), Col(C.Signer, "Who signs off")]),
            ]),
            Part("User Acceptance Testing (UAT)", null,
            [
                Fd(F.UatWho, "Who tests", "Names or roles, and how many people."),
                Fd(F.UatData, "Test data", "Real samples, anonymized data, or data prepared for testing."),
                Fd(F.UatPeriod, "Test period", "Start and end dates."),
                Fd(F.UatPass, "Pass criteria", "What must work before go-live, and which defects are acceptable."),
                Fd(F.UatSignOff, "Who signs off"),
            ]),
            Part("Rollout and Training", null,
            [
                Fd(F.GoLive, "Go-live approach", "All at once, by department or branch, or in phases."),
                Fd(F.ParallelRunning, "Parallel running", "Keep the old process alongside the new one? For how long?"),
                Fd(F.LaunchData, "Data to load before launch"),
                Fd(F.Training, "Training", "Who is trained, in what format, and by whom."),
                Fd(F.Adoption, "Adoption measures", "How you will know people are using it."),
                Fd(F.Rollback, "Rollback plan", "What happens if go-live fails."),
            ]),
            Part("Support After Launch", null,
            [
                Fd(F.SupportWho, "Who supports the app", "Internal team or external."),
                Fd(F.IssueReporting, "Issue reporting", "How users report problems."),
                Fd(F.ResponseTimes, "Response and fix times", "Example: critical issues answered within 4 hours."),
                Fd(F.MaintenanceWindows, "Maintenance windows"),
                Fd(F.FutureChanges, "Future changes", "Who requests and approves enhancements."),
            ]),
            Part("Sign-off and Change Control", null,
            [
                Fd(F.ChangeControl, "Changing an approved requirement", "Who may request a change, who approves it, and how its effect on time and cost is assessed."),
            ],
            [
                Tbl(T.Approvers, "Approvers", null, null,
                    [Col(C.Approves, "Approves"), Col(C.Approver, "Approver"), Col(C.Role, "Role"), Opt(C.Date, "Date")],
                    "Business Requirements", "Technical Requirements", "Final delivery"),
            ]),
        ]),

        new(13, "Attachments Checklist", "Files that will help build the app. Mark each one you will provide; uploads arrive in a later release.",
        [
            Part(null, null, tables:
            [
                Tbl(T.Attachments, "Attachments", null, null,
                    [Col(C.Item, "Attachment"), Pick(C.Needed, "Will provide", Choices.YesNo), Long(C.Notes, "Notes")],
                    "Existing code or repository", "Data files (Excel / CSV / JSON)", "Sketches or screenshots",
                    "Logo and brand files", "API documentation", "Sample documents (invoices, forms, reports)"),
            ]),
        ]),

        new(14, "Open Questions and Assumptions", "Anything you are unsure about or want advice on, and the dependencies and risks.",
        [
            Part(null, null, tables:
            [
                Tbl(T.OpenQuestions, "Open questions", "Related to: a BR ID when the question affects a requirement.", "Q",
                [
                    Long(C.Question, "Question"), Col(C.RelatedTo, "Related to"),
                    Pick(C.Status, "Status", Choices.QuestionStatus), Long(C.Answer, "Answer"),
                ]),
            ]),
            Part("Dependencies and Risks", null, tables:
            [
                Tbl(T.Risks, "Dependencies and risks", null, null,
                [
                    Col(C.Item, "Item"), Pick(C.Type, "Type", Choices.RiskType), Col(C.Owner, "Owner"),
                    Long(C.Impact, "Impact if it fails"), Long(C.Mitigation, "Mitigation or date needed"),
                ]),
            ]),
        ]),
    ];
}
