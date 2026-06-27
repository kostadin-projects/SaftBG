using System.IO;

namespace Saft.Bg.Validation
{
    /// <summary>
    /// Validates a SAF-T document and reports any problems.
    /// <para>
    /// This is the abstraction (port) consumers depend on. Concrete strategies — XSD schema
    /// validation (<c>Saft.Bg.Validation.Xsd.XsdSaftValidator</c>) and, later, Schematron
    /// business-rule validation — are interchangeable implementations (Open/Closed) and can be
    /// combined via a composite.
    /// </para>
    /// </summary>
    public interface ISaftValidator
    {
        /// <summary>
        /// Validates the SAF-T XML read from <paramref name="xml"/>. The stream is read to the end
        /// but not disposed by the validator.
        /// </summary>
        /// <param name="xml">A readable stream positioned at the start of the SAF-T document.</param>
        /// <returns>The collected errors and warnings; never <c>null</c>.</returns>
        SaftValidationResult Validate(Stream xml);
    }
}
