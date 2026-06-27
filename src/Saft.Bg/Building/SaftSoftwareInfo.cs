using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// Identifies the software that produced the SAF-T file (Header / Software* fields).
    /// </summary>
    public sealed class SaftSoftwareInfo
    {
        /// <summary>Creates software identification info.</summary>
        public SaftSoftwareInfo(string companyName, string id, string version)
        {
            CompanyName = Guard.NotNullOrWhiteSpace(companyName, nameof(companyName));
            Id = Guard.NotNullOrWhiteSpace(id, nameof(id));
            Version = Guard.NotNullOrWhiteSpace(version, nameof(version));
        }

        /// <summary>Name of the company that produces the accounting software.</summary>
        public string CompanyName { get; }

        /// <summary>Identifier / name of the software product.</summary>
        public string Id { get; }

        /// <summary>Version of the software product.</summary>
        public string Version { get; }
    }
}
