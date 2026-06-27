using System.IO;
using Saft.Bg.Schema;

namespace Saft.Bg.Serialization
{
    /// <summary>
    /// Reads a SAF-T XML document into the strongly-typed <see cref="AuditFile"/> model.
    /// Separated from <see cref="ISaftWriter"/> so consumers depend only on what they use
    /// (Interface Segregation).
    /// </summary>
    public interface ISaftReader
    {
        /// <summary>Deserializes a SAF-T document from <paramref name="xml"/>.</summary>
        /// <param name="xml">A readable stream positioned at the start of the document.</param>
        /// <returns>The parsed audit file.</returns>
        AuditFile Read(Stream xml);
    }
}
