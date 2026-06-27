using System.IO;
using Saft.Bg.Schema;

namespace Saft.Bg.Serialization
{
    /// <summary>
    /// Writes a strongly-typed <see cref="AuditFile"/> model out as SAF-T XML.
    /// Separated from <see cref="ISaftReader"/> (Interface Segregation).
    /// </summary>
    public interface ISaftWriter
    {
        /// <summary>Serializes <paramref name="auditFile"/> as SAF-T XML to <paramref name="destination"/>.</summary>
        /// <param name="destination">A writable stream; not disposed by the writer.</param>
        /// <param name="auditFile">The audit file to write.</param>
        void Write(Stream destination, AuditFile auditFile);
    }
}
