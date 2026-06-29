using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A tax code with its rate (maps to a SAF-T <c>TaxTable/TaxTableEntry</c> with one
    /// <c>TaxCodeDetails</c>). <see cref="TaxType"/> and <see cref="TaxCode"/> are NRA nomenclature values.
    /// </summary>
    public sealed class SaftTaxCode
    {
        /// <summary>Creates a tax-table entry.</summary>
        /// <param name="taxType">NRA tax type code (e.g. VAT).</param>
        /// <param name="taxCode">NRA tax code within the type.</param>
        /// <param name="description">Human-readable description.</param>
        /// <param name="taxPercentage">The tax rate, as a percentage (e.g. 20 for 20%).</param>
        public SaftTaxCode(string taxType, string taxCode, string description, decimal taxPercentage)
        {
            TaxType = Guard.NotNullOrWhiteSpace(taxType, nameof(taxType));
            TaxCode = Guard.NotNullOrWhiteSpace(taxCode, nameof(taxCode));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            TaxPercentage = taxPercentage;
        }

        /// <summary>NRA tax type code.</summary>
        public string TaxType { get; }

        /// <summary>NRA tax code.</summary>
        public string TaxCode { get; }

        /// <summary>Human-readable description.</summary>
        public string Description { get; }

        /// <summary>Tax rate as a percentage.</summary>
        public decimal TaxPercentage { get; }
    }
}
