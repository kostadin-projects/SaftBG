using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// The information needed to build a SAF-T <c>Header</c>. This is the clean, vendor-facing input
    /// model; the builder maps it onto the generated schema types.
    /// </summary>
    public sealed class SaftHeaderInfo
    {
        /// <summary>Creates header info for the given period.</summary>
        /// <param name="dateCreated">Date the file was produced.</param>
        /// <param name="software">Producing software identification.</param>
        /// <param name="company">The reporting company.</param>
        /// <param name="period">The period the file covers.</param>
        public SaftHeaderInfo(
            DateTime dateCreated,
            SaftSoftwareInfo software,
            SaftCompanyInfo company,
            SaftReportingPeriod period)
        {
            DateCreated = dateCreated;
            Software = Guard.NotNull(software, nameof(software));
            Company = Guard.NotNull(company, nameof(company));
            Period = Guard.NotNull(period, nameof(period));
        }

        /// <summary>Date the file was created.</summary>
        public DateTime DateCreated { get; }

        /// <summary>Producing-software identification.</summary>
        public SaftSoftwareInfo Software { get; }

        /// <summary>The reporting company.</summary>
        public SaftCompanyInfo Company { get; }

        /// <summary>The period the file covers.</summary>
        public SaftReportingPeriod Period { get; }

        /// <summary>SAF-T schema version token. Defaults to "007".</summary>
        public string AuditFileVersion { get; set; } = "007";

        /// <summary>ISO 3166-1 alpha-2 country code. Defaults to "BG".</summary>
        public string Country { get; set; } = "BG";

        /// <summary>Optional region code (e.g. "BG-22").</summary>
        public string? Region { get; set; }

        /// <summary>Tax reporting jurisdiction. Defaults to "NRA".</summary>
        public string TaxReportingJurisdiction { get; set; } = "NRA";
    }
}
