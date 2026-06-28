using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A company bank account (maps to the SAF-T <c>BankAccount</c> block).
    /// </summary>
    /// <remarks>
    /// The schema models the account as a choice: <em>either</em> an <c>IBANNumber</c>, <em>or</em> a
    /// domestic <c>AccountNumber</c> + bank <c>SortCode</c>. This type uses the IBAN branch, which is
    /// the common case and needs no separate bank-identification details.
    /// </remarks>
    public sealed class SaftBankAccount
    {
        /// <summary>Creates a bank account from its IBAN.</summary>
        /// <param name="iban">Account IBAN.</param>
        /// <param name="accountName">Optional account holder name.</param>
        public SaftBankAccount(string iban, string? accountName = null)
        {
            Iban = Guard.NotNullOrWhiteSpace(iban, nameof(iban));
            AccountName = accountName;
        }

        /// <summary>Account IBAN.</summary>
        public string Iban { get; }

        /// <summary>Optional account holder name.</summary>
        public string? AccountName { get; }
    }
}
