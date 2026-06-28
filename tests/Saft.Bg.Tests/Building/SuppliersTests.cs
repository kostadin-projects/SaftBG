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

/// <summary>Builds the Suppliers section and checks it is schema-valid (not-yet-built sections filtered out).</summary>
public sealed class SuppliersTests
{
    private readonly ITestOutputHelper _output;

    public SuppliersTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static SaftSupplier SampleSupplier() => new SaftSupplier(
        supplierId: "SUP-1",
        name: "Доставчик ООД",
        registrationNumber: "203456789",
        address: new SaftAddress("ул. Доставчишка", "9", "Варна", "9000"),
        accountId: "401",
        openingBalance: 300m,
        closingBalance: 150m);

    [Fact]
    public void Added_suppliers_appear_in_master_files()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddSupplier(SampleSupplier())
            .Build();

        Assert.NotNull(audit.MasterFilesMonthly);
        Assert.Single(audit.MasterFilesMonthly.Suppliers);
        Assert.Equal("SUP-1", audit.MasterFilesMonthly.Suppliers[0].SupplierId);
    }

    [Fact]
    public void Suppliers_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddSupplier(SampleSupplier())
            .Build();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        string[] notBuiltYet =
        {
            "'GeneralLedgerAccounts'", "'Customers'", "'TaxTable'", "'UOMTable'", "'Products'",
            "'AuditFile'",
        };
        var supplierErrors = result.Errors
            .Where(e => !notBuiltYet.Any(s => e.Message.Contains(s)))
            .ToList();

        foreach (var e in supplierErrors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            supplierErrors.Count == 0,
            $"Suppliers section had {supplierErrors.Count} schema error(s); first: " +
            (supplierErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
