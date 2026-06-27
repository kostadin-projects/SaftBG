using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace Saft.Bg.Validation.Xsd
{
    /// <summary>
    /// Validates SAF-T documents against the official NRA XSD schema (structural / well-formedness
    /// level). Business rules that the XSD cannot express are handled separately by a Schematron
    /// validator implementing the same <see cref="ISaftValidator"/> port.
    /// </summary>
    /// <remarks>
    /// Instances are immutable and the compiled <see cref="XmlSchemaSet"/> is thread-safe for
    /// concurrent validation, so a single validator can be shared (e.g. registered as a singleton).
    /// </remarks>
    public sealed class XsdSaftValidator : ISaftValidator
    {
        private readonly XmlSchemaSet _schemas;

        /// <summary>
        /// Creates a validator over an already-compiled schema set. Prefer the
        /// <see cref="FromSchemaFile"/> / <see cref="FromSchemaReader"/> factories for the common case.
        /// </summary>
        public XsdSaftValidator(XmlSchemaSet schemas)
        {
            _schemas = schemas ?? throw new ArgumentNullException(nameof(schemas));
            if (!_schemas.IsCompiled)
            {
                _schemas.Compile();
            }
        }

        /// <summary>Builds a validator from the official NRA XSD file on disk.</summary>
        public static XsdSaftValidator FromSchemaFile(string xsdPath)
        {
            if (string.IsNullOrWhiteSpace(xsdPath)) throw new ArgumentException("Path must be provided.", nameof(xsdPath));
            using (var reader = XmlReader.Create(xsdPath))
            {
                return FromSchemaReader(reader);
            }
        }

        /// <summary>Builds a validator from a reader over the NRA XSD (file, embedded resource, etc.).</summary>
        public static XsdSaftValidator FromSchemaReader(XmlReader xsdReader)
        {
            if (xsdReader is null) throw new ArgumentNullException(nameof(xsdReader));
            var set = new XmlSchemaSet();
            // targetNamespace == null -> use the one declared in the schema (mf:nra:dgti:dxxxx:declaration:v1)
            set.Add(null, xsdReader);
            set.Compile();
            return new XsdSaftValidator(set);
        }

        /// <inheritdoc />
        public SaftValidationResult Validate(Stream xml)
        {
            if (xml is null) throw new ArgumentNullException(nameof(xml));

            var messages = new List<SaftValidationMessage>();

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = _schemas,
                DtdProcessing = DtdProcessing.Prohibit,
            };
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationEventHandler += (sender, e) =>
            {
                var ex = e.Exception;
                messages.Add(new SaftValidationMessage(
                    e.Severity,
                    e.Message,
                    ex?.LineNumber ?? 0,
                    ex?.LinePosition ?? 0));
            };

            using (var reader = XmlReader.Create(xml, settings))
            {
                while (reader.Read())
                {
                    // Pull the whole document through the validating reader; the event handler
                    // above collects every schema violation as it is encountered.
                }
            }

            return new SaftValidationResult(messages);
        }
    }
}
