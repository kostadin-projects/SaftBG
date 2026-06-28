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
/// End-to-end milestone: build a <em>fully</em> schema-valid SAF-T file from scratch using the
/// lightest document type (Annual: fixed assets + asset transactions).
/// <para>
/// The Header comes from <see cref="SaftDocumentBuilder"/>; the Annual body is assembled directly
/// from the generated schema types here. It also documents the minimal valid Annual structure that
/// the BG schema requires. A clean vendor-facing builder API for the body is a later step (the
/// product focus is the Monthly document).
/// </para>
/// </summary>
public sealed class AnnualDocumentTests
{
    private readonly ITestOutputHelper _output;

    public AnnualDocumentTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Builds_a_fully_schema_valid_annual_file()
    {
        AuditFile audit = BuildAnnualDocument();

        var serializer = new XmlSaftSerializer();
        using var stream = new MemoryStream();
        ((ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        ISaftValidator validator = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd);
        var result = validator.Validate(stream);

        foreach (var e in result.Errors)
        {
            _output.WriteLine(e.ToString());
        }

        Assert.True(
            result.IsValid,
            $"Document had {result.Errors.Count} schema error(s); first: " +
            (result.Errors.FirstOrDefault()?.ToString() ?? "<none>"));
    }

    private static AuditFile BuildAnnualDocument()
    {
        var company = new SaftCompanyInfo(
            "201234567", "Примерна Фирма ЕООД",
            new SaftAddress("ул. Тестова", "12", "София", "1000"),
            "201234567", "BG201234567", "Иван", "Иванов", "Иван Иванов",
            new SaftBankAccount("BG80BNBG96611020345678"));
        var header = new SaftHeaderInfo(
            new System.DateTime(2026, 2, 2),
            new SaftSoftwareInfo("Acme", "AcmeERP", "1.0"),
            company, SaftReportingPeriod.Month(2026, 1));

        AuditFile audit = new SaftDocumentBuilder().WithHeader(header).Build();

        audit.MasterFilesAnnual = BuildAssets();
        audit.SourceDocumentsAnnual = BuildAssetTransactions();
        return audit;
    }

    private static MasterFilesAnnual BuildAssets()
    {
        var asset = new AssetsAsset
        {
            AssetId = "ДА0001",
            AccountId = "206",
            Description = "Test asset",
            DateOfAcquisition = new System.DateTime(2025, 1, 10),
            StartUpDate = new System.DateTime(2025, 1, 15),
            Valuations = new AssetsAssetValuations(),
        };
        asset.AssetSupplier.Add(new AssetsAssetAssetSupplier
        {
            SupplierName = "Доставчик ЕООД",
            SupplierId = "203456789",
            PostalAddress = new AddressStructure { City = "София", Country = "BG" },
        });

        var sap = new AssetsAssetValuationsValuationSap
        {
            ValuationClass = "206",
            AssetLifeYearValue = 4,
            AssetLifeYearValueSpecified = true,
            DepreciationMethod = "Линеен",
        };
        sap.ExtraordinaryDepreciationsForPeriod.Add(
            new AssetsAssetValuationsValuationSapExtraordinaryDepreciationsForPeriodExtraordinaryDepreciationForPeriod
            {
                ExtraordinaryDepreciationMethod = "Линеен",
            });
        asset.Valuations.ValuationSap.Add(sap);
        asset.Valuations.ValuationDap.Add(new AssetsAssetValuationsValuationDap
        {
            ValuationClass = "202",
            CategoryTaxDepreciable = "ДМА",
            MonthChangeAssetValue = "3",
            MonthSuspensionResumptionAccrual = "6",
            MonthWriteOffAccounting = "9",
            MonthWriteOffTax = "10",
            NumberMonthsDepreciationDuring = "10",
        });

        var mfa = new MasterFilesAnnual();
        mfa.Assets.Add(asset);
        return mfa;
    }

    private static SourceDocumentsAnnual BuildAssetTransactions()
    {
        var txnValuations = new AssetTransactionsAssetTransactionAssetTransactionValuations
        {
            AssetTransactionValuation = new AssetTransactionsAssetTransactionAssetTransactionValuationsAssetTransactionValuation(),
        };
        var at = new AssetTransactions { NumberOfAssetTransactions = "1" };
        at.AssetTransaction.Add(new AssetTransactionsAssetTransaction
        {
            AssetTransactionId = "1",
            AssetId = "ДА0001",
            AssetTransactionType = "30",
            Description = "Амортизация",
            AssetTransactionDate = new System.DateTime(2025, 1, 31),
            TransactionId = "1",
            AssetTransactionValuations = txnValuations,
        });
        return new SourceDocumentsAnnual { AssetTransactions = at };
    }
}
