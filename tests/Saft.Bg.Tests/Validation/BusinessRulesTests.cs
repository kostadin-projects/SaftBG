using System;
using System.IO;
using System.Linq;
using Saft.Bg.Building;
using Saft.Bg.Schema;
using Saft.Bg.Serialization;
using Saft.Bg.Serialization.Xml;
using Saft.Bg.Validation;
using Saft.Bg.Validation.BusinessRules;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Validation;

public sealed class BusinessRulesTests
{
    private readonly ITestOutputHelper _output;

    public BusinessRulesTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo Header() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static byte[] Serialize(AuditFile audit)
    {
        var serializer = new XmlSaftSerializer();
        using var ms = new MemoryStream();
        ((ISaftWriter)serializer).Write(ms, audit);
        return ms.ToArray();
    }

    [Fact]
    public void Balanced_general_ledger_passes_business_rules()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(Header())
            .AddJournal(new SaftJournal("J1", "Журнал", "GL", new[]
            {
                new SaftJournalEntry("T1", new DateTime(2026, 1, 15), "Продажба", "INV-1", new[]
                {
                    SaftJournalLine.DebitLine("L1", "411", 120m, "Вземане"),
                    SaftJournalLine.CreditLine("L2", "702", 100m, "Приход"),
                    SaftJournalLine.CreditLine("L3", "4532", 20m, "ДДС"),
                }),
            }))
            .Build();

        var result = new BusinessRulesSaftValidator().Validate(new MemoryStream(Serialize(audit)));

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.Message)));
    }

    [Fact]
    public void Unbalanced_transaction_is_detected()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(Header())
            .AddJournal(new SaftJournal("J1", "Журнал", "GL", new[]
            {
                new SaftJournalEntry("T1", new DateTime(2026, 1, 15), "Грешка", "INV-1", new[]
                {
                    SaftJournalLine.DebitLine("L1", "411", 120m, "Вземане"),
                    SaftJournalLine.CreditLine("L2", "702", 90m, "Приход"), // unbalanced (120 != 90)
                }),
            }))
            .Build();

        var result = new BusinessRulesSaftValidator().Validate(new MemoryStream(Serialize(audit)));

        foreach (var e in result.Errors) _output.WriteLine(e.Message);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Message.Contains("not balanced"));
    }

    [Fact]
    public void Composite_runs_both_xsd_and_business_rules()
    {
        // Header-only document: XSD reports the missing body; business rules add nothing (no GL).
        AuditFile audit = new SaftDocumentBuilder().WithHeader(Header()).Build();

        ISaftValidator composite = new CompositeSaftValidator(
            XsdSaftValidator.FromSchemaFile(TestPaths.Xsd),
            new BusinessRulesSaftValidator());

        var result = composite.Validate(new MemoryStream(Serialize(audit)));

        // The XSD "needs a MasterFiles section" error must be present (composite ran the XSD strategy).
        Assert.Contains(result.Errors, e => e.Message.Contains("MasterFiles"));
    }
}
