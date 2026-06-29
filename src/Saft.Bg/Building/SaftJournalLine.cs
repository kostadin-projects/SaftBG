namespace Saft.Bg.Building
{
    /// <summary>
    /// A single posting line within a journal entry (maps to a SAF-T
    /// <c>GeneralLedgerEntries/Journal/Transaction/TransactionLine</c>). A line posts either a debit
    /// or a credit amount to an account.
    /// </summary>
    public sealed class SaftJournalLine
    {
        private SaftJournalLine(
            string recordId, string accountId, string description, decimal debit, decimal credit,
            string taxType, string taxCode, decimal taxAmount)
        {
            RecordId = Guard.NotNullOrWhiteSpace(recordId, nameof(recordId));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            Debit = debit;
            Credit = credit;
            TaxType = Guard.NotNullOrWhiteSpace(taxType, nameof(taxType));
            TaxCode = Guard.NotNullOrWhiteSpace(taxCode, nameof(taxCode));
            TaxAmount = taxAmount;
        }

        /// <summary>Creates a debit line. Tax info defaults to the zero-rate code.</summary>
        public static SaftJournalLine DebitLine(
            string recordId, string accountId, decimal amount, string description,
            string taxType = "ДДС", string taxCode = "0", decimal taxAmount = 0m)
            => new SaftJournalLine(recordId, accountId, description, amount, 0m, taxType, taxCode, taxAmount);

        /// <summary>Creates a credit line. Tax info defaults to the zero-rate code.</summary>
        public static SaftJournalLine CreditLine(
            string recordId, string accountId, decimal amount, string description,
            string taxType = "ДДС", string taxCode = "0", decimal taxAmount = 0m)
            => new SaftJournalLine(recordId, accountId, description, 0m, amount, taxType, taxCode, taxAmount);

        /// <summary>Line record identifier.</summary>
        public string RecordId { get; }

        /// <summary>The account this line posts to.</summary>
        public string AccountId { get; }

        /// <summary>Line description.</summary>
        public string Description { get; }

        /// <summary>Debit amount (0 for a credit line).</summary>
        public decimal Debit { get; }

        /// <summary>Credit amount (0 for a debit line).</summary>
        public decimal Credit { get; }

        /// <summary>NRA tax type code for the line.</summary>
        public string TaxType { get; }

        /// <summary>NRA tax code for the line.</summary>
        public string TaxCode { get; }

        /// <summary>Tax amount for the line.</summary>
        public decimal TaxAmount { get; }

        /// <summary>True if this is a debit line.</summary>
        public bool IsDebit => Credit == 0m;
    }
}
