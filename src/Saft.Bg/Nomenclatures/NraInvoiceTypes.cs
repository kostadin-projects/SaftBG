using System.Collections.Generic;

namespace Saft.Bg.Nomenclatures
{
    /// <summary>
    /// NRA nomenclature of invoice / document types (the <c>InvoiceType</c> field), per the VAT Act
    /// regulations.
    /// </summary>
    public static class NraInvoiceTypes
    {
        /// <summary>Invoice (Фактура).</summary>
        public const string Invoice = "01";

        /// <summary>Debit note (Дебитно известие).</summary>
        public const string DebitNote = "02";

        /// <summary>Credit note (Кредитно известие).</summary>
        public const string CreditNote = "03";

        /// <summary>Call-off stock register, dispatched (Наредба).</summary>
        public const string CallOffStockDispatched = "04";

        /// <summary>Call-off stock register, received.</summary>
        public const string CallOffStockReceived = "05";

        /// <summary>Customs declaration (Митническа декларация).</summary>
        public const string CustomsDeclaration = "07";

        /// <summary>Protocol or other document (Протокол или друг документ).</summary>
        public const string Protocol = "09";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            [Invoice] = "Фактура",
            [DebitNote] = "Дебитно известие",
            [CreditNote] = "Кредитно известие",
            [CallOffStockDispatched] = "Регистър на стоки под режим складиране до поискване, изпратени",
            [CallOffStockReceived] = "Регистър на стоки под режим складиране до поискване, получени",
            [CustomsDeclaration] = "Митническа декларация",
            [Protocol] = "Протокол или друг документ",
        };

        /// <summary>All known invoice-type codes and their descriptions.</summary>
        public static IReadOnlyDictionary<string, string> All => Descriptions;

        /// <summary>True if <paramref name="code"/> is a known NRA invoice-type code.</summary>
        public static bool IsKnown(string? code) => !string.IsNullOrEmpty(code) && Descriptions.ContainsKey(code!);
    }
}
