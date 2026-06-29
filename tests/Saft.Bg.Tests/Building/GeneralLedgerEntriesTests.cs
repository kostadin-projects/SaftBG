using System;
using System.IO;
using System.Linq;
using Saft.Bg.Building;
using Saft.Bg.Schema;
using Saft.Bg.Serialization;
using Saft.Bg.Serialization.Xml;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Building;

/// <summary>Builds the GeneralLedgerEntries section (journals, transactions, lines, control totals).</summary>
public sealed class GeneralLedgerEntriesTests
{
    private readonly ITestOutputHelper _output;

    public GeneralLedgerEntriesTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static SaftJournal SampleJournal() => new SaftJournal(
        "J1", "Главен журнал", "GL",
        new[]
        {
            new SaftJournalEntry("T1", new DateTime(2026, 1, 15), "Продажба", "INV-1",
                new[]
                {
                    SaftJournalLine.DebitLine("L1", "411", 120m, "Вземане от клиент"),
                    SaftJournalLine.CreditLine("L2", "702", 100m, "Приход"),
                    SaftJournalLine.CreditLine("L3", "4532", 20m, "ДДС"),
                }),
        });

    [Fact]
    public void Control_totals_are_computed_from_lines()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddJournal(SampleJournal())
            .Build();

        Assert.NotNull(audit.GeneralLedgerEntries);
        Assert.Equal("1", audit.GeneralLedgerEntries.NumberOfEntries);
        Assert.Equal(120m, audit.GeneralLedgerEntries.TotalDebit);
        Assert.Equal(120m, audit.GeneralLedgerEntries.TotalCredit);
    }

    [Fact]
    public void General_ledger_entries_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddJournal(SampleJournal())
            .Build();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        // Not built yet: master tables, corresponding-accounts report, source documents.
        string[] notBuiltYet =
        {
            "'MasterFilesMonthly'", "'CorrespondingAccountsReport'", "'SourceDocumentsMonthly'", "'AuditFile'",
        };
        var glErrors = result.Errors
            .Where(e => !notBuiltYet.Any(s => e.Message.Contains(s)))
            .ToList();

        foreach (var e in glErrors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            glErrors.Count == 0,
            $"GeneralLedgerEntries had {glErrors.Count} schema error(s); first: " +
            (glErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
