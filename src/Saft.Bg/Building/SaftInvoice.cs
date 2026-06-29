using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Saft.Bg.Nomenclatures;

namespace Saft.Bg.Building
{
    /// <summary>A sales invoice (maps to a SAF-T <c>SalesInvoices/Invoice</c>).</summary>
    public sealed class SaftInvoice
    {
        /// <summary>Creates a sales invoice.</summary>
        /// <param name="invoiceNo">Invoice number.</param>
        /// <param name="customerId">Customer identifier.</param>
        /// <param name="customerName">Customer name.</param>
        /// <param name="customerAddress">Customer billing address.</param>
        /// <param name="accountId">Receivable account (e.g. "411").</param>
        /// <param name="invoiceDate">Invoice date.</param>
        /// <param name="invoiceType">NRA invoice type code (e.g. "01").</param>
        /// <param name="sourceId">Source system identifier.</param>
        /// <param name="transactionId">Linked GL transaction identifier.</param>
        /// <param name="lines">Invoice lines (at least one).</param>
        public SaftInvoice(
            string invoiceNo,
            string customerId,
            string customerName,
            SaftAddress customerAddress,
            string accountId,
            DateTime invoiceDate,
            string invoiceType,
            string sourceId,
            string transactionId,
            IEnumerable<SaftInvoiceLine> lines)
        {
            InvoiceNo = Guard.NotNullOrWhiteSpace(invoiceNo, nameof(invoiceNo));
            CustomerId = Guard.NotNullOrWhiteSpace(customerId, nameof(customerId));
            CustomerName = Guard.NotNullOrWhiteSpace(customerName, nameof(customerName));
            CustomerAddress = Guard.NotNull(customerAddress, nameof(customerAddress));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            InvoiceDate = invoiceDate;
            InvoiceType = Guard.NotNullOrWhiteSpace(invoiceType, nameof(invoiceType));
            if (!NraInvoiceTypes.IsKnown(InvoiceType))
            {
                throw new ArgumentException(
                    $"'{InvoiceType}' is not a known NRA invoice-type code (see NraInvoiceTypes).",
                    nameof(invoiceType));
            }
            SourceId = Guard.NotNullOrWhiteSpace(sourceId, nameof(sourceId));
            TransactionId = Guard.NotNullOrWhiteSpace(transactionId, nameof(transactionId));
            Lines = new ReadOnlyCollection<SaftInvoiceLine>(Guard.NotNull(lines, nameof(lines)).ToList());
            if (Lines.Count == 0)
            {
                throw new ArgumentException("An invoice needs at least one line.", nameof(lines));
            }
        }

        /// <summary>Invoice number.</summary>
        public string InvoiceNo { get; }

        /// <summary>Customer identifier.</summary>
        public string CustomerId { get; }

        /// <summary>Customer name.</summary>
        public string CustomerName { get; }

        /// <summary>Customer billing address.</summary>
        public SaftAddress CustomerAddress { get; }

        /// <summary>Receivable account.</summary>
        public string AccountId { get; }

        /// <summary>Invoice date.</summary>
        public DateTime InvoiceDate { get; }

        /// <summary>NRA invoice type code.</summary>
        public string InvoiceType { get; }

        /// <summary>Source system identifier.</summary>
        public string SourceId { get; }

        /// <summary>Linked GL transaction identifier.</summary>
        public string TransactionId { get; }

        /// <summary>Invoice lines.</summary>
        public IReadOnlyList<SaftInvoiceLine> Lines { get; }
    }
}
