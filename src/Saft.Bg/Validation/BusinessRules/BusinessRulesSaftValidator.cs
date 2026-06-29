using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Schema;
using Saft.Bg.Schema;
using Saft.Bg.Serialization;
using Saft.Bg.Serialization.Xml;

namespace Saft.Bg.Validation.BusinessRules
{
    /// <summary>
    /// Validates cross-field business rules that the XSD cannot express (double-entry balance,
    /// reconciliation of control totals, entry counts). Complements <c>XsdSaftValidator</c> as a
    /// second <see cref="ISaftValidator"/> strategy; combine them with <see cref="CompositeSaftValidator"/>.
    /// </summary>
    public sealed class BusinessRulesSaftValidator : ISaftValidator
    {
        private readonly ISaftReader _reader;

        /// <summary>Creates a validator using the given reader to parse the document.</summary>
        public BusinessRulesSaftValidator(ISaftReader reader)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        }

        /// <summary>Creates a validator using the default XML reader.</summary>
        public BusinessRulesSaftValidator() : this(new XmlSaftSerializer())
        {
        }

        /// <inheritdoc />
        public SaftValidationResult Validate(Stream xml)
        {
            if (xml is null) throw new ArgumentNullException(nameof(xml));

            var audit = _reader.Read(xml);
            var messages = new List<SaftValidationMessage>();

            CheckGeneralLedgerEntries(audit, messages);

            return new SaftValidationResult(messages);
        }

        private static void CheckGeneralLedgerEntries(AuditFile audit, List<SaftValidationMessage> messages)
        {
            var gle = audit.GeneralLedgerEntries;
            if (gle is null)
            {
                return;
            }

            int transactionCount = 0;
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;

            foreach (var journal in gle.Journal)
            {
                foreach (var transaction in journal.Transaction)
                {
                    transactionCount++;

                    decimal txDebit = 0m;
                    decimal txCredit = 0m;
                    foreach (var line in transaction.TransactionLine)
                    {
                        txDebit += line.DebitAmount?.Amount ?? 0m;
                        txCredit += line.CreditAmount?.Amount ?? 0m;
                    }

                    if (txDebit != txCredit)
                    {
                        messages.Add(Error(
                            $"Transaction '{transaction.TransactionId}' is not balanced: " +
                            $"debit {Money(txDebit)} != credit {Money(txCredit)}."));
                    }

                    totalDebit += txDebit;
                    totalCredit += txCredit;
                }
            }

            if (gle.TotalDebit != totalDebit)
            {
                messages.Add(Error(
                    $"GeneralLedgerEntries TotalDebit ({Money(gle.TotalDebit)}) does not match the sum of line debits ({Money(totalDebit)})."));
            }

            if (gle.TotalCredit != totalCredit)
            {
                messages.Add(Error(
                    $"GeneralLedgerEntries TotalCredit ({Money(gle.TotalCredit)}) does not match the sum of line credits ({Money(totalCredit)})."));
            }

            if (totalDebit != totalCredit)
            {
                messages.Add(Error(
                    $"GeneralLedgerEntries are not balanced overall: total debit {Money(totalDebit)} != total credit {Money(totalCredit)}."));
            }

            if (!CountMatches(gle.NumberOfEntries, transactionCount))
            {
                messages.Add(Error(
                    $"GeneralLedgerEntries NumberOfEntries ('{gle.NumberOfEntries}') does not match the actual transaction count ({transactionCount})."));
            }
        }

        private static bool CountMatches(string declared, int actual)
            => int.TryParse(declared, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n == actual;

        private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        private static SaftValidationMessage Error(string message)
            => new SaftValidationMessage(XmlSeverityType.Error, message, 0, 0);
    }
}
