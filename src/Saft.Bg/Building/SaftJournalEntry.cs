using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A journal entry / transaction (maps to a SAF-T <c>GeneralLedgerEntries/Journal/Transaction</c>):
    /// a dated, balanced set of debit and credit posting lines.
    /// </summary>
    public sealed class SaftJournalEntry
    {
        /// <summary>Creates a journal entry.</summary>
        /// <param name="transactionId">Transaction identifier.</param>
        /// <param name="transactionDate">Transaction date.</param>
        /// <param name="description">Transaction description.</param>
        /// <param name="sourceId">Source document / system identifier.</param>
        /// <param name="lines">The debit and credit posting lines (at least one).</param>
        public SaftJournalEntry(
            string transactionId,
            DateTime transactionDate,
            string description,
            string sourceId,
            IEnumerable<SaftJournalLine> lines)
        {
            TransactionId = Guard.NotNullOrWhiteSpace(transactionId, nameof(transactionId));
            TransactionDate = transactionDate;
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            SourceId = Guard.NotNullOrWhiteSpace(sourceId, nameof(sourceId));
            Lines = new ReadOnlyCollection<SaftJournalLine>(
                Guard.NotNull(lines, nameof(lines)).ToList());
            if (Lines.Count == 0)
            {
                throw new ArgumentException("A journal entry needs at least one line.", nameof(lines));
            }
        }

        /// <summary>Transaction identifier.</summary>
        public string TransactionId { get; }

        /// <summary>Transaction date.</summary>
        public DateTime TransactionDate { get; }

        /// <summary>Transaction description.</summary>
        public string Description { get; }

        /// <summary>Source document / system identifier.</summary>
        public string SourceId { get; }

        /// <summary>The posting lines.</summary>
        public IReadOnlyList<SaftJournalLine> Lines { get; }
    }
}
