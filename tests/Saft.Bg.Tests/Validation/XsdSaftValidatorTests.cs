using System.Linq;
using Saft.Bg.Validation;
using Saft.Bg.Validation.Xsd;
using Xunit;
using Xunit.Abstractions;

namespace Saft.Bg.Tests.Validation;

/// <summary>
/// Step-1 spike: prove the official NRA XSD V_1.0.2 is correctly wired in and that the three
/// official sample files validate against it. This exercises the <see cref="ISaftValidator"/> port
/// through its XSD implementation.
/// </summary>
public sealed class XsdSaftValidatorTests
{
    private readonly ITestOutputHelper _output;

    public XsdSaftValidatorTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Official_xsd_compiles()
    {
        // Act / Assert: building the validator compiles the schema set; throws on a broken XSD.
        var validator = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd);

        Assert.NotNull(validator);
    }

    [Theory]
    [InlineData("Monthly")]
    [InlineData("Annual")]
    [InlineData("OnDemand")]
    public void Official_sample_files_are_schema_valid(string kind)
    {
        // Arrange
        ISaftValidator validator = XsdSaftValidator.FromSchemaFile(TestPaths.Xsd);
        var samplePath = kind switch
        {
            "Monthly" => TestPaths.MonthlySample,
            "Annual" => TestPaths.AnnualSample,
            "OnDemand" => TestPaths.OnDemandSample,
            _ => throw new System.ArgumentOutOfRangeException(nameof(kind)),
        };

        // Act
        var result = validator.ValidateFile(samplePath);

        // Report (useful when a sample drifts from the schema version)
        foreach (var msg in result.Messages.Take(20))
        {
            _output.WriteLine(msg.ToString());
        }

        // Assert
        Assert.True(
            result.IsValid,
            $"{kind} sample had {result.Errors.Count} schema error(s); first: " +
            (result.Errors.FirstOrDefault()?.ToString() ?? "<none>"));
    }
}
