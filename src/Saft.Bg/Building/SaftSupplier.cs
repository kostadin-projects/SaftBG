using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A supplier (maps to a SAF-T <c>Suppliers/Supplier</c> entry, whose identifying details are a
    /// nested company structure).
    /// </summary>
    public sealed class SaftSupplier
    {
        /// <summary>Creates a supplier.</summary>
        /// <param name="supplierId">The supplier's identifier in the company's system.</param>
        /// <param name="name">Supplier legal name.</param>
        /// <param name="registrationNumber">Supplier registration number (ЕИК / UIC).</param>
        /// <param name="address">Supplier address.</param>
        /// <param name="accountId">The general-ledger account this supplier posts to (e.g. "401").</param>
        /// <param name="openingBalance">Opening balance for the period.</param>
        /// <param name="closingBalance">Closing balance for the period.</param>
        public SaftSupplier(
            string supplierId,
            string name,
            string registrationNumber,
            SaftAddress address,
            string accountId,
            decimal openingBalance = 0m,
            decimal closingBalance = 0m)
        {
            SupplierId = Guard.NotNullOrWhiteSpace(supplierId, nameof(supplierId));
            Name = Guard.NotNullOrWhiteSpace(name, nameof(name));
            RegistrationNumber = Guard.NotNullOrWhiteSpace(registrationNumber, nameof(registrationNumber));
            Address = Guard.NotNull(address, nameof(address));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            OpeningBalance = openingBalance;
            ClosingBalance = closingBalance;
        }

        /// <summary>The supplier's identifier in the company's system.</summary>
        public string SupplierId { get; }

        /// <summary>Supplier legal name.</summary>
        public string Name { get; }

        /// <summary>Supplier registration number (ЕИК / UIC).</summary>
        public string RegistrationNumber { get; }

        /// <summary>Supplier address.</summary>
        public SaftAddress Address { get; }

        /// <summary>General-ledger account this supplier posts to.</summary>
        public string AccountId { get; }

        /// <summary>Opening balance for the period.</summary>
        public decimal OpeningBalance { get; }

        /// <summary>Closing balance for the period.</summary>
        public decimal ClosingBalance { get; }
    }
}
