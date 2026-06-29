using System;
using Saft.Bg.Nomenclatures;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A payment (maps to a SAF-T <c>Payments/Payment</c> with a single payment line). Models the
    /// common case of one settlement posting; multi-line payments can be added later.
    /// </summary>
    public sealed class SaftPayment
    {
        /// <summary>Creates a payment.</summary>
        /// <param name="paymentRefNo">Payment reference number.</param>
        /// <param name="transactionId">Linked GL transaction identifier.</param>
        /// <param name="paymentMethod">NRA payment-method code.</param>
        /// <param name="paymentDate">Payment date.</param>
        /// <param name="sourceId">Source system identifier.</param>
        /// <param name="accountId">Account the payment line posts to.</param>
        /// <param name="amount">Payment amount.</param>
        /// <param name="isDebit">True for a debit posting, false for credit.</param>
        /// <param name="description">Payment description.</param>
        /// <param name="taxType">NRA tax type code.</param>
        /// <param name="taxCode">NRA tax code.</param>
        /// <param name="taxAmount">Tax amount.</param>
        public SaftPayment(
            string paymentRefNo,
            string transactionId,
            string paymentMethod,
            DateTime paymentDate,
            string sourceId,
            string accountId,
            decimal amount,
            bool isDebit,
            string description,
            string taxType = "ДДС",
            string taxCode = "0",
            decimal taxAmount = 0m)
        {
            PaymentRefNo = Guard.NotNullOrWhiteSpace(paymentRefNo, nameof(paymentRefNo));
            TransactionId = Guard.NotNullOrWhiteSpace(transactionId, nameof(transactionId));
            PaymentMethod = Guard.NotNullOrWhiteSpace(paymentMethod, nameof(paymentMethod));
            if (!NraPaymentMethods.IsKnown(PaymentMethod))
            {
                throw new ArgumentException(
                    $"'{PaymentMethod}' is not a known NRA payment-method code (see NraPaymentMethods).",
                    nameof(paymentMethod));
            }
            PaymentDate = paymentDate;
            SourceId = Guard.NotNullOrWhiteSpace(sourceId, nameof(sourceId));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            Amount = amount;
            IsDebit = isDebit;
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            TaxType = Guard.NotNullOrWhiteSpace(taxType, nameof(taxType));
            TaxCode = Guard.NotNullOrWhiteSpace(taxCode, nameof(taxCode));
            TaxAmount = taxAmount;
        }

        /// <summary>Payment reference number.</summary>
        public string PaymentRefNo { get; }

        /// <summary>Linked GL transaction identifier.</summary>
        public string TransactionId { get; }

        /// <summary>NRA payment-method code.</summary>
        public string PaymentMethod { get; }

        /// <summary>Payment date.</summary>
        public DateTime PaymentDate { get; }

        /// <summary>Source system identifier.</summary>
        public string SourceId { get; }

        /// <summary>Account the payment line posts to.</summary>
        public string AccountId { get; }

        /// <summary>Payment amount.</summary>
        public decimal Amount { get; }

        /// <summary>True for a debit posting.</summary>
        public bool IsDebit { get; }

        /// <summary>Payment description.</summary>
        public string Description { get; }

        /// <summary>NRA tax type code.</summary>
        public string TaxType { get; }

        /// <summary>NRA tax code.</summary>
        public string TaxCode { get; }

        /// <summary>Tax amount.</summary>
        public decimal TaxAmount { get; }
    }
}
