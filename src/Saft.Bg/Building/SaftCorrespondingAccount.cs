using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Saft.Bg.Building
{
    /// <summary>
    /// One line of the corresponding-accounts report (maps to a SAF-T
    /// <c>CorrespondingAccountsReport/CorrespondingAccountReport</c>): an account's opening/closing
    /// balances and its turnovers against corresponding accounts for the period.
    /// </summary>
    public sealed class SaftCorrespondingAccount
    {
        /// <summary>Creates a corresponding-accounts report line.</summary>
        /// <param name="lineNo">Line number within the report.</param>
        /// <param name="accountId">The account this line reports on.</param>
        /// <param name="openingDebit">Debit opening balance.</param>
        /// <param name="openingCredit">Credit opening balance.</param>
        /// <param name="closingDebit">Debit closing balance.</param>
        /// <param name="closingCredit">Credit closing balance.</param>
        /// <param name="entries">Turnovers against corresponding accounts (at least one).</param>
        public SaftCorrespondingAccount(
            string lineNo,
            string accountId,
            decimal openingDebit,
            decimal openingCredit,
            decimal closingDebit,
            decimal closingCredit,
            IEnumerable<SaftCorrespondingAccountEntry> entries)
        {
            LineNo = Guard.NotNullOrWhiteSpace(lineNo, nameof(lineNo));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            OpeningDebit = openingDebit;
            OpeningCredit = openingCredit;
            ClosingDebit = closingDebit;
            ClosingCredit = closingCredit;
            Entries = new ReadOnlyCollection<SaftCorrespondingAccountEntry>(
                Guard.NotNull(entries, nameof(entries)).ToList());
            if (Entries.Count == 0)
            {
                throw new ArgumentException("At least one corresponding-account entry is required.", nameof(entries));
            }
        }

        /// <summary>Line number within the report.</summary>
        public string LineNo { get; }

        /// <summary>The account this line reports on.</summary>
        public string AccountId { get; }

        /// <summary>Debit opening balance.</summary>
        public decimal OpeningDebit { get; }

        /// <summary>Credit opening balance.</summary>
        public decimal OpeningCredit { get; }

        /// <summary>Debit closing balance.</summary>
        public decimal ClosingDebit { get; }

        /// <summary>Credit closing balance.</summary>
        public decimal ClosingCredit { get; }

        /// <summary>Turnovers against corresponding accounts.</summary>
        public IReadOnlyList<SaftCorrespondingAccountEntry> Entries { get; }
    }

    /// <summary>A turnover against a single corresponding account.</summary>
    public sealed class SaftCorrespondingAccountEntry
    {
        /// <summary>Creates a corresponding-account turnover entry.</summary>
        public SaftCorrespondingAccountEntry(string correspondingAccountId, decimal debitTurnover, decimal creditTurnover)
        {
            CorrespondingAccountId = Guard.NotNullOrWhiteSpace(correspondingAccountId, nameof(correspondingAccountId));
            DebitTurnover = debitTurnover;
            CreditTurnover = creditTurnover;
        }

        /// <summary>The corresponding account.</summary>
        public string CorrespondingAccountId { get; }

        /// <summary>Debit turnover against the corresponding account.</summary>
        public decimal DebitTurnover { get; }

        /// <summary>Credit turnover against the corresponding account.</summary>
        public decimal CreditTurnover { get; }
    }
}
