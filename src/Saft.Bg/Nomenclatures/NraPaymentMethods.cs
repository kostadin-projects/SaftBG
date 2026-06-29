using System.Collections.Generic;

namespace Saft.Bg.Nomenclatures
{
    /// <summary>
    /// NRA nomenclature of payment methods (the <c>PaymentMethod</c> field of a payment).
    /// </summary>
    public static class NraPaymentMethods
    {
        /// <summary>Cash (Пари в брой).</summary>
        public const string Cash = "01";

        /// <summary>Set-off / netting (Прихващане).</summary>
        public const string SetOff = "02";

        /// <summary>Cashless / bank transfer (Безкасово плащане).</summary>
        public const string Cashless = "03";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            [Cash] = "Пари в брой",
            [SetOff] = "Прихващане",
            [Cashless] = "Безкасово плащане",
        };

        /// <summary>All known payment-method codes and their descriptions.</summary>
        public static IReadOnlyDictionary<string, string> All => Descriptions;

        /// <summary>True if <paramref name="code"/> is a known NRA payment-method code.</summary>
        public static bool IsKnown(string? code) => !string.IsNullOrEmpty(code) && Descriptions.ContainsKey(code!);
    }
}
