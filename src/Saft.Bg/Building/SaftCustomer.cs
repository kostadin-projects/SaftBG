using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A customer (maps to a SAF-T <c>Customers/Customer</c> entry, whose identifying details are a
    /// nested company structure).
    /// </summary>
    public sealed class SaftCustomer
    {
        /// <summary>Creates a customer.</summary>
        /// <param name="customerId">The customer's identifier in the company's system.</param>
        /// <param name="name">Customer legal name.</param>
        /// <param name="registrationNumber">Customer registration number (ЕИК / UIC).</param>
        /// <param name="address">Customer address.</param>
        /// <param name="accountId">The general-ledger account this customer posts to (e.g. "411").</param>
        /// <param name="nameLatin">Latin transliteration of the name (defaults to <paramref name="name"/>).</param>
        /// <param name="openingBalance">Opening balance for the period.</param>
        /// <param name="closingBalance">Closing balance for the period.</param>
        public SaftCustomer(
            string customerId,
            string name,
            string registrationNumber,
            SaftAddress address,
            string accountId,
            string? nameLatin = null,
            decimal openingBalance = 0m,
            decimal closingBalance = 0m)
        {
            CustomerId = Guard.NotNullOrWhiteSpace(customerId, nameof(customerId));
            Name = Guard.NotNullOrWhiteSpace(name, nameof(name));
            RegistrationNumber = Guard.NotNullOrWhiteSpace(registrationNumber, nameof(registrationNumber));
            Address = Guard.NotNull(address, nameof(address));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            NameLatin = string.IsNullOrWhiteSpace(nameLatin) ? Name : nameLatin!;
            OpeningBalance = openingBalance;
            ClosingBalance = closingBalance;
        }

        /// <summary>The customer's identifier in the company's system.</summary>
        public string CustomerId { get; }

        /// <summary>Customer legal name.</summary>
        public string Name { get; }

        /// <summary>Latin transliteration of the name.</summary>
        public string NameLatin { get; }

        /// <summary>Customer registration number (ЕИК / UIC).</summary>
        public string RegistrationNumber { get; }

        /// <summary>Customer address.</summary>
        public SaftAddress Address { get; }

        /// <summary>General-ledger account this customer posts to.</summary>
        public string AccountId { get; }

        /// <summary>Opening balance for the period.</summary>
        public decimal OpeningBalance { get; }

        /// <summary>Closing balance for the period.</summary>
        public decimal ClosingBalance { get; }
    }
}
