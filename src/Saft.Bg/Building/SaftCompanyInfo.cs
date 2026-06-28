using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// Identifies the reporting company (maps to the SAF-T <c>Company</c> header block).
    /// </summary>
    public sealed class SaftCompanyInfo
    {
        /// <summary>Creates company info.</summary>
        /// <param name="registrationNumber">Company registration number (ЕИК / UIC).</param>
        /// <param name="name">Legal name of the company.</param>
        /// <param name="address">Registered address.</param>
        /// <param name="taxRegistrationNumber">Tax registration number.</param>
        /// <param name="taxNumber">VAT / tax number (e.g. "BG123456789").</param>
        /// <param name="contactFirstName">First name of the company contact person (required by SAF-T).</param>
        /// <param name="contactLastName">Last name of the company contact person (required by SAF-T).</param>
        /// <param name="beneficialOwnerName">Beneficial owner name in Cyrillic (required by SAF-T).</param>
        /// <param name="bankAccount">Company bank account (required by SAF-T).</param>
        public SaftCompanyInfo(
            string registrationNumber,
            string name,
            SaftAddress address,
            string taxRegistrationNumber,
            string taxNumber,
            string contactFirstName,
            string contactLastName,
            string beneficialOwnerName,
            SaftBankAccount bankAccount)
        {
            RegistrationNumber = Guard.NotNullOrWhiteSpace(registrationNumber, nameof(registrationNumber));
            Name = Guard.NotNullOrWhiteSpace(name, nameof(name));
            Address = Guard.NotNull(address, nameof(address));
            TaxRegistrationNumber = Guard.NotNullOrWhiteSpace(taxRegistrationNumber, nameof(taxRegistrationNumber));
            TaxNumber = Guard.NotNullOrWhiteSpace(taxNumber, nameof(taxNumber));
            ContactFirstName = Guard.NotNullOrWhiteSpace(contactFirstName, nameof(contactFirstName));
            ContactLastName = Guard.NotNullOrWhiteSpace(contactLastName, nameof(contactLastName));
            BeneficialOwnerName = Guard.NotNullOrWhiteSpace(beneficialOwnerName, nameof(beneficialOwnerName));
            BankAccount = Guard.NotNull(bankAccount, nameof(bankAccount));
        }

        /// <summary>Company registration number (ЕИК / UIC).</summary>
        public string RegistrationNumber { get; }

        /// <summary>Legal company name.</summary>
        public string Name { get; }

        /// <summary>Registered address.</summary>
        public SaftAddress Address { get; }

        /// <summary>Tax registration number.</summary>
        public string TaxRegistrationNumber { get; }

        /// <summary>VAT / tax number.</summary>
        public string TaxNumber { get; }

        /// <summary>Contact person first name.</summary>
        public string ContactFirstName { get; }

        /// <summary>Contact person last name.</summary>
        public string ContactLastName { get; }

        /// <summary>Beneficial owner name (Cyrillic).</summary>
        public string BeneficialOwnerName { get; }

        /// <summary>Company bank account.</summary>
        public SaftBankAccount BankAccount { get; }
    }
}
