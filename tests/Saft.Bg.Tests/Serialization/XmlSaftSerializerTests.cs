using System.IO;
using System.Linq;
using Saft.Bg.Schema;
using Saft.Bg.Serialization;
using Saft.Bg.Serialization.Xml;
using Saft.Bg.Validation;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Serialization;

/// <summary>
/// Step-3 spike: prove the generated models can faithfully read a real NRA sample and write it
/// back out as schema-valid SAF-T (read → object graph → write → re-validate).
/// </summary>
public sealed class XmlSaftSerializerTests
{
    private readonly ITestOutputHelper _output;

    public XmlSaftSerializerTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Monthly_sample_deserializes_into_audit_file()
    {
        ISaftReader reader = new XmlSaftSerializer();

        AuditFile audit;
        using (var fs = File.OpenRead(TestPaths.MonthlySample))
        {
            audit = reader.Read(fs);
        }

        Assert.NotNull(audit);
        Assert.NotNull(audit.Header);
    }

    [Fact]
    public void Monthly_sample_round_trips_and_stays_schema_valid()
    {
        var serializer = new XmlSaftSerializer();
        ISaftValidator validator = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd);

        // Read the official sample into the object graph.
        AuditFile audit;
        using (var fs = File.OpenRead(TestPaths.MonthlySample))
        {
            audit = ((ISaftReader)serializer).Read(fs);
        }

        // Write it back out.
        using var roundTripped = new MemoryStream();
        ((ISaftWriter)serializer).Write(roundTripped, audit);
        roundTripped.Position = 0;

        // The serialized output must still satisfy the official XSD.
        var result = validator.Validate(roundTripped);

        foreach (var msg in result.Messages.Take(20))
        {
            _output.WriteLine(msg.ToString());
        }

        Assert.True(
            result.IsValid,
            $"Round-tripped XML had {result.Errors.Count} schema error(s); first: " +
            (result.Errors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
