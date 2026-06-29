using System;
using Saft.Bg.Nomenclatures;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A general-ledger account from the company's chart of accounts (maps to a SAF-T
    /// <c>GeneralLedgerAccounts/Account</c> entry).
    /// </summary>
    /// <remarks>
    /// <see cref="GroupingCategory"/> and <see cref="GroupingCode"/> map the company's own account to
    /// the NRA standardized account taxonomy. This mapping is the core domain value of the library;
    /// strongly-typed nomenclatures for it are introduced later.
    /// </remarks>
    public sealed class SaftAccount
    {
        /// <summary>Creates a chart-of-accounts entry.</summary>
        /// <param name="accountId">The company's own account number/identifier.</param>
        /// <param name="description">Account name/description.</param>
        /// <param name="taxpayerAccountId">The taxpayer's account identifier.</param>
        /// <param name="groupingCategory">NRA grouping category code.</param>
        /// <param name="groupingCode">NRA grouping code.</param>
        /// <param name="accountType">Account type (active / passive / bifunctional).</param>
        /// <param name="openingBalance">Opening balance for the period.</param>
        /// <param name="closingBalance">Closing balance for the period.</param>
        public SaftAccount(
            string accountId,
            string description,
            string taxpayerAccountId,
            string groupingCategory,
            string groupingCode,
            SaftAccountType accountType,
            decimal openingBalance = 0m,
            decimal closingBalance = 0m)
        {
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            TaxpayerAccountId = Guard.NotNullOrWhiteSpace(taxpayerAccountId, nameof(taxpayerAccountId));
            GroupingCategory = Guard.NotNullOrWhiteSpace(groupingCategory, nameof(groupingCategory));
            GroupingCode = Guard.NotNullOrWhiteSpace(groupingCode, nameof(groupingCode));
            if (!NraAccounts.IsKnown(GroupingCode))
            {
                throw new ArgumentException(
                    $"'{GroupingCode}' is not a known NRA account grouping code. " +
                    "GroupingCode must map the account to the NRA standardized chart of accounts (see NraAccounts).",
                    nameof(groupingCode));
            }

            AccountType = accountType;
            OpeningBalance = openingBalance;
            ClosingBalance = closingBalance;
        }

        /// <summary>The company's own account number/identifier.</summary>
        public string AccountId { get; }

        /// <summary>Account name/description.</summary>
        public string Description { get; }

        /// <summary>The taxpayer's account identifier.</summary>
        public string TaxpayerAccountId { get; }

        /// <summary>NRA grouping category code (account taxonomy).</summary>
        public string GroupingCategory { get; }

        /// <summary>NRA grouping code (account taxonomy).</summary>
        public string GroupingCode { get; }

        /// <summary>Account type.</summary>
        public SaftAccountType AccountType { get; }

        /// <summary>Opening balance for the period.</summary>
        public decimal OpeningBalance { get; }

        /// <summary>Closing balance for the period.</summary>
        public decimal ClosingBalance { get; }
    }

    /// <summary>The general-ledger account types allowed by the SAF-T schema.</summary>
    public enum SaftAccountType
    {
        /// <summary>Active (asset) account.</summary>
        Active,

        /// <summary>Passive (liability/equity) account.</summary>
        Passive,

        /// <summary>Bifunctional account.</summary>
        Bifunctional,
    }
}
