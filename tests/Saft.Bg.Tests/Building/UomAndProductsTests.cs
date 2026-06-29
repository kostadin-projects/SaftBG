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

/// <summary>Builds the UOMTable and Products sections and checks each is schema-valid.</summary>
public sealed class UomAndProductsTests
{
    private readonly ITestOutputHelper _output;

    public UomAndProductsTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static int SectionErrors(AuditFile audit, params string[] notBuiltYet)
    {
        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;
        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);
        return result.Errors.Count(e => !notBuiltYet.Any(s => e.Message.Contains(s)));
    }

    [Fact]
    public void Uom_table_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddUnitOfMeasure(new SaftUnitOfMeasure("бр", "брой"))
            .Build();

        Assert.Single(audit.MasterFilesMonthly!.UomTable);
        int errors = SectionErrors(audit,
            "'GeneralLedgerAccounts'", "'Customers'", "'Suppliers'", "'TaxTable'", "'Products'", "'AuditFile'");
        Assert.Equal(0, errors);
    }

    [Fact]
    public void Products_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddProduct(new SaftProduct("P-1", "1", "Стоки", "Тестов продукт", "00000000", "бр"))
            .Build();

        Assert.Single(audit.MasterFilesMonthly!.Products);
        int errors = SectionErrors(audit,
            "'GeneralLedgerAccounts'", "'Customers'", "'Suppliers'", "'TaxTable'", "'UOMTable'", "'AuditFile'");
        Assert.Equal(0, errors);
    }
}
