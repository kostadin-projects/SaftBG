using System;
using System.IO;
using System.Linq;
using Saft.Bg.Building;
using Saft.Bg.Schema;
using Saft.Bg.Serialization;
using Saft.Bg.Serialization.Xml;
using Saft.Bg.Validation;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Building;

/// <summary>
/// Builds the chart-of-accounts section (GeneralLedgerAccounts) and checks it is schema-valid.
/// The document as a whole is still incomplete (other monthly tables, GL entries and source
/// documents are added in later steps), so only Account-element errors are asserted against.
/// </summary>
public sealed class ChartOfAccountsTests
{
    private readonly ITestOutputHelper _output;

    public ChartOfAccountsTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    [Fact]
    public void Added_accounts_appear_in_monthly_master_files()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddAccount(new SaftAccount("501", "Каса", "501", "AS", "501", SaftAccountType.Active))
            .AddAccount(new SaftAccount("411", "Клиенти", "411", "AS", "411", SaftAccountType.Active))
            .Build();

        Assert.NotNull(audit.MasterFilesMonthly);
        Assert.Equal(2, audit.MasterFilesMonthly.GeneralLedgerAccounts.Count);
        Assert.Equal("Каса", audit.MasterFilesMonthly.GeneralLedgerAccounts[0].AccountDescription);
    }

    [Fact]
    public void Chart_of_accounts_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddAccount(new SaftAccount("501", "Каса", "501", "AS", "501", SaftAccountType.Active))
            .AddAccount(new SaftAccount("401", "Доставчици", "401", "PS", "401", SaftAccountType.Passive))
            .Build();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        // Ignore errors from the other monthly tables / sections not built yet.
        var accountErrors = result.Errors
            .Where(e => e.Message.Contains("'Account'") || e.Message.Contains("GroupingCategory")
                        || e.Message.Contains("AccountType") || e.Message.Contains("GroupingCode"))
            .ToList();

        foreach (var e in accountErrors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            accountErrors.Count == 0,
            $"Chart-of-accounts section had {accountErrors.Count} schema error(s); first: " +
            (accountErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
