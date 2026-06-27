using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Saft.Bg.Schema;

namespace Saft.Bg.Serialization.Xml
{
    /// <summary>
    /// Reads and writes SAF-T documents using <see cref="XmlSerializer"/> over the generated
    /// <see cref="AuditFile"/> model. Implements both ports; consumers can depend on whichever
    /// they need.
    /// </summary>
    /// <remarks>
    /// The underlying <see cref="XmlSerializer"/> is created once and cached (it is expensive to
    /// build and thread-safe to reuse), so a single instance can be shared.
    /// </remarks>
    public sealed class XmlSaftSerializer : ISaftReader, ISaftWriter
    {
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(AuditFile));

        /// <inheritdoc />
        public AuditFile Read(Stream xml)
        {
            if (xml is null) throw new ArgumentNullException(nameof(xml));

            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit };
            using (var reader = XmlReader.Create(xml, settings))
            {
                var parsed = Serializer.Deserialize(reader);
                if (parsed is not AuditFile auditFile)
                {
                    throw new InvalidDataException(
                        "The XML did not deserialize to a SAF-T AuditFile root element.");
                }

                return auditFile;
            }
        }

        /// <inheritdoc />
        public void Write(Stream destination, AuditFile auditFile)
        {
            if (destination is null) throw new ArgumentNullException(nameof(destination));
            if (auditFile is null) throw new ArgumentNullException(nameof(auditFile));

            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                Indent = true,
                CloseOutput = false,
            };
            using (var writer = XmlWriter.Create(destination, settings))
            {
                Serializer.Serialize(writer, auditFile);
            }
        }
    }
}
