using System.Xml.Schema;

namespace Saft.Bg.Validation
{
    /// <summary>
    /// A single schema-validation message (error or warning) produced while validating
    /// a SAF-T document against the official NRA XSD.
    /// </summary>
    public sealed class SaftValidationMessage
    {
        /// <summary>Creates a new validation message.</summary>
        public SaftValidationMessage(XmlSeverityType severity, string message, int lineNumber, int linePosition)
        {
            Severity = severity;
            Message = message;
            LineNumber = lineNumber;
            LinePosition = linePosition;
        }

        /// <summary>Whether this message is an error or a warning.</summary>
        public XmlSeverityType Severity { get; }

        /// <summary>Human-readable description of the problem.</summary>
        public string Message { get; }

        /// <summary>1-based line number in the source document, or 0 if unknown.</summary>
        public int LineNumber { get; }

        /// <summary>1-based column number in the source document, or 0 if unknown.</summary>
        public int LinePosition { get; }

        /// <inheritdoc />
        public override string ToString() =>
            $"{Severity} ({LineNumber},{LinePosition}): {Message}";
    }
}
