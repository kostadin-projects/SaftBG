using System;
using System.IO;
using System.Linq;
using Saft.Bg.Building;
using Saft.Bg.Schema;
using Saft.Bg.Serialization.Xml;
using Saft.Bg.Validation;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Building;

/// <summary>
/// Step-4 spike: prove we can BUILD a SAF-T document from clean, vendor-facing input (not just
/// round-trip an existing file) and that the result is schema-valid.
/// </summary>
public sealed class SaftDocumentBuilderTests
{
    private readonly ITestOutputHelper _output;

    public SaftDocumentBuilderTests(ITestOutputHelper output) => _output = output;

    private static SaftHeaderInfo SampleHeader() => new SaftHeaderInfo(
        dateCreated: new DateTime(2026, 2, 2),
        software: new SaftSoftwareInfo("Acme Software OOD", "AcmeERP", "1.0"),
        company: new SaftCompanyInfo(
            registrationNumber: "201234567",
            name: "Примерна Фирма ЕООД",
            address: new SaftAddress("ул. Тестова", "12", "София", "1000"),
            taxRegistrationNumber: "201234567",
            taxNumber: "BG201234567",
            contactFirstName: "Иван",
            contactLastName: "Иванов",
            beneficialOwnerName: "Иван Иванов",
            bankAccount: new SaftBankAccount(iban: "BG80BNBG96611020345678")),
        period: SaftReportingPeriod.Month(2026, 1));

    [Fact]
    public void Builds_audit_file_with_header()
    {
        ISaftDocumentBuilder builder = new SaftDocumentBuilder();

        AuditFile audit = builder.WithHeader(SampleHeader()).Build();

        Assert.NotNull(audit.Header);
        Assert.Equal("Примерна Фирма ЕООД", audit.Header.Company.Name);
    }

    [Fact]
    public void Built_document_header_is_schema_valid()
    {
        // The whole Header block built from clean input must be schema-valid. The document as a whole
        // is intentionally still missing its body (MasterFiles + source documents), so the only
        // tolerated schema error is the AuditFile-level "needs a MasterFiles section" one.
        ISaftDocumentBuilder builder = new SaftDocumentBuilder();
        var serializer = new XmlSaftSerializer();
        ISaftValidator validator = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd);

        AuditFile audit = builder.WithHeader(SampleHeader()).Build();

        using var stream = new MemoryStream();
        ((Saft.Bg.Serialization.ISaftWriter)serializer).Write(stream, audit);
        stream.Position = 0;

        var result = validator.Validate(stream);

        var headerErrors = result.Errors
            .Where(e => !e.Message.Contains("MasterFiles"))
            .ToList();

        foreach (var msg in headerErrors)
        {
            _output.WriteLine(msg.ToString());
        }

        Assert.True(
            headerErrors.Count == 0,
            $"Header produced {headerErrors.Count} unexpected schema error(s); first: " +
            (headerErrors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
