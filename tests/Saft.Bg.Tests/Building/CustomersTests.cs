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

/// <summary>Builds the Customers section and checks it is schema-valid (other sections filtered out).</summary>
public sealed class CustomersTests
{
    private readonly ITestOutputHelper _output;

    public CustomersTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static SaftCustomer SampleCustomer() => new SaftCustomer(
        customerId: "CUST-1",
        name: "Клиент ООД",
        registrationNumber: "202345678",
        address: new SaftAddress("ул. Клиентска", "5", "Пловдив", "4000"),
        accountId: "411",
        openingBalance: 100m,
        closingBalance: 250m);

    [Fact]
    public void Added_customers_appear_in_master_files()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddCustomer(SampleCustomer())
            .Build();

        Assert.NotNull(audit.MasterFilesMonthly);
        Assert.Single(audit.MasterFilesMonthly.Customers);
        Assert.Equal("CUST-1", audit.MasterFilesMonthly.Customers[0].CustomerId);
    }

    [Fact]
    public void Customers_section_is_schema_valid()
    {
        AuditFile audit = new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            .AddCustomer(SampleCustomer())
            .Build();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        // Errors expected from sections not built yet (other tables / GL entries / source docs).
        string[] notBuiltYet =
        {
            "'GeneralLedgerAccounts'", "'Suppliers'", "'TaxTable'", "'UOMTable'", "'Products'",
            "'AuditFile'",
        };
        var customerErrors = result.Errors
            .Where(e => !notBuiltYet.Any(s => e.Message.Contains(s)))
            .ToList();

        foreach (var e in customerErrors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            customerErrors.Count == 0,
            $"Customers section had {customerErrors.Count} schema error(s); first: " +
            (customerErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
