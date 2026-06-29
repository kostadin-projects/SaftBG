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

/// <summary>Builds the TaxTable section and checks it is schema-valid (not-yet-built sections filtered out).</summary>
public sealed class TaxTableTests
{
    private readonly ITestOutputHelper _output;

    public TaxTableTests(ITestOutputHelper output) => _output = output;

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
    public void Added_tax_codes_appear_in_master_files()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddTaxCode(new SaftTaxCode("ДДС", "1", "ДДС 20%", 20m))
            .Build();

        Assert.NotNull(audit.MasterFilesMonthly);
        Assert.Single(audit.MasterFilesMonthly.TaxTable);
        Assert.Equal("ДДС", audit.MasterFilesMonthly.TaxTable[0].TaxType);
    }

    [Fact]
    public void Tax_table_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddTaxCode(new SaftTaxCode("ДДС", "1", "ДДС 20%", 20m))
            .AddTaxCode(new SaftTaxCode("ДДС", "2", "ДДС 0%", 0m))
            .Build();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        string[] notBuiltYet =
        {
            "'GeneralLedgerAccounts'", "'Customers'", "'Suppliers'", "'UOMTable'", "'Products'",
            "'AuditFile'",
        };
        var taxErrors = result.Errors
            .Where(e => !notBuiltYet.Any(s => e.Message.Contains(s)))
            .ToList();

        foreach (var e in taxErrors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            taxErrors.Count == 0,
            $"TaxTable section had {taxErrors.Count} schema error(s); first: " +
            (taxErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
