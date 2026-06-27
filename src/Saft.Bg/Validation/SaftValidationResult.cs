using System.Collections.Generic;
using System.Linq;

namespace Saft.Bg.Validation
{
    /// <summary>
    /// The outcome of validating a SAF-T document against the official NRA XSD schema.
    /// </summary>
    public sealed class SaftValidationResult
    {
        /// <summary>Creates a result from the collected messages.</summary>
        public SaftValidationResult(IReadOnlyList<SaftValidationMessage> messages)
        {
            Messages = messages;
            Errors = messages.Where(m => m.Severity == System.Xml.Schema.XmlSeverityType.Error).ToList();
            Warnings = messages.Where(m => m.Severity == System.Xml.Schema.XmlSeverityType.Warning).ToList();
        }

        /// <summary>All messages (errors and warnings), in document order.</summary>
        public IReadOnlyList<SaftValidationMessage> Messages { get; }

        /// <summary>Only the error messages.</summary>
        public IReadOnlyList<SaftValidationMessage> Errors { get; }

        /// <summary>Only the warning messages.</summary>
        public IReadOnlyList<SaftValidationMessage> Warnings { get; }

        /// <summary>True when there are no errors (warnings are allowed).</summary>
        public bool IsValid => Errors.Count == 0;
    }
}
