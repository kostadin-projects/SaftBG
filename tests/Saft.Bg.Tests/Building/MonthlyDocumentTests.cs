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

/// <summary>End-to-end: assemble a full Monthly document and check whether it is fully schema-valid.</summary>
public sealed class MonthlyDocumentTests
{
    private readonly ITestOutputHelper _output;

    public MonthlyDocumentTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        new DateTime(2026, 2, 2),
        new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
        new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678")),
        SaftReportingPeriod.Month(2026, 1));

    private static AuditFile BuildFullMonthly()
    {
        return new SaftDocumentBuilder()
            .WithHeader(SampleHeader())
            // master files (six required tables)
            .AddAccount(new SaftAccount("501", "Каса", "501", "AS", "501", SaftAccountType.Active, 1000m, 1120m))
            .AddAccount(new SaftAccount("411", "Клиенти", "411", "AS", "411", SaftAccountType.Active))
            .AddAccount(new SaftAccount("702", "Приходи", "702", "PS", "702", SaftAccountType.Passive))
            .AddAccount(new SaftAccount("4532", "ДДС продажби", "4532", "PS", "4532", SaftAccountType.Passive))
            .AddCustomer(new SaftCustomer("CUST-1", "Клиент ООД", "202345678",
                new SaftAddress("ул. Клиентска", "5", "Пловдив", "4000"), "411"))
            .AddSupplier(new SaftSupplier("SUP-1", "Доставчик ООД", "203456789",
                new SaftAddress("ул. Доставчишка", "9", "Варна", "9000"), "401"))
            .AddTaxCode(new SaftTaxCode("ДДС", "1", "ДДС 20%", 20m))
            .AddUnitOfMeasure(new SaftUnitOfMeasure("бр", "брой"))
            .AddProduct(new SaftProduct("P-1", "1", "Стоки", "Тестов продукт", "00000000", "бр"))
            // general-ledger entries
            .AddJournal(new SaftJournal("J1", "Главен журнал", "GL", new[]
            {
                new SaftJournalEntry("T1", new DateTime(2026, 1, 15), "Продажба", "INV-1", new[]
                {
                    SaftJournalLine.DebitLine("L1", "411", 120m, "Вземане от клиент"),
                    SaftJournalLine.CreditLine("L2", "702", 100m, "Приход"),
                    SaftJournalLine.CreditLine("L3", "4532", 20m, "ДДС"),
                }),
            }))
            // corresponding-accounts report
            .AddCorrespondingAccount(new SaftCorrespondingAccount("1", "411", 0m, 0m, 120m, 0m, new[]
            {
                new SaftCorrespondingAccountEntry("702", 100m, 0m),
                new SaftCorrespondingAccountEntry("4532", 20m, 0m),
            }))
            // source documents (sales invoice)
            .AddSalesInvoice(new SaftInvoice(
                invoiceNo: "1003",
                customerId: "CUST-1",
                customerName: "Клиент ООД",
                customerAddress: new SaftAddress("ул. Клиентска", "5", "Пловдив", "4000"),
                accountId: "411",
                invoiceDate: new DateTime(2026, 1, 14),
                invoiceType: "01",
                sourceId: "AcmeERP",
                transactionId: "T1",
                lines: new[]
                {
                    new SaftInvoiceLine("1", "702", "P-1", "Тестов продукт", "1",
                        1m, "бр", 100m, 100m, "ДДС", "1", 20m),
                }))
            .AddPurchaseInvoice(new SaftInvoice(
                invoiceNo: "P-2001",
                customerId: "SUP-1",
                customerName: "Доставчик ООД",
                customerAddress: new SaftAddress("ул. Доставчишка", "9", "Варна", "9000"),
                accountId: "401",
                invoiceDate: new DateTime(2026, 1, 20),
                invoiceType: "01",
                sourceId: "AcmeERP",
                transactionId: "T1",
                lines: new[]
                {
                    new SaftInvoiceLine("1", "601", "P-1", "Материали", "1",
                        2m, "бр", 50m, 100m, "ДДС", "1", 20m),
                }))
            .AddPayment(new SaftPayment(
                paymentRefNo: "PAY-1",
                transactionId: "T1",
                paymentMethod: "BANK",
                paymentDate: new DateTime(2026, 1, 16),
                sourceId: "AcmeERP",
                accountId: "501",
                amount: 120m,
                isDebit: true,
                description: "Плащане по фактура 1003"))
            .Build();
    }

    [Fact]
    public void Full_monthly_document_is_schema_valid()
    {
        // A complete Monthly document: six master tables + GL entries + corresponding-accounts
        // report + source documents (sales invoice, purchase invoice, payment). Must be fully valid.
        AuditFile audit = BuildFullMonthly();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd).Validate(stream);

        foreach (var e in result.Errors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            result.IsValid,
            $"Full monthly document had {result.Errors.Count} schema error(s); first: " +
            (result.Errors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
