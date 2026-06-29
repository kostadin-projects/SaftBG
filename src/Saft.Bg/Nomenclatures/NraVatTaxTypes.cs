using System.Collections.Generic;

namespace Saft.Bg.Nomenclatures
{
    /// <summary>
    /// NRA nomenclature of VAT tax regimes (the <c>TaxType</c> field of the company's
    /// <c>TaxRegistration</c>).
    /// </summary>
    public static class NraVatTaxTypes
    {
        /// <summary>Taxable person registered for VAT.</summary>
        public const string VatRegistered = "100010";

        /// <summary>Any other taxable person.</summary>
        public const string OtherTaxablePerson = "100020";

        /// <summary>Non-taxable person.</summary>
        public const string NonTaxablePerson = "100030";

        private static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            [VatRegistered] = "Данъчно задължено лице, регистрирано за целите на ДДС",
            [OtherTaxablePerson] = "Всяко друго данъчно задължено лице",
            [NonTaxablePerson] = "Данъчно незадължено лице",
        };

        /// <summary>All known VAT tax-type codes and their descriptions.</summary>
        public static IReadOnlyDictionary<string, string> All => Descriptions;

        /// <summary>True if <paramref name="code"/> is a known NRA VAT tax-type code.</summary>
        public static bool IsKnown(string? code) => !string.IsNullOrEmpty(code) && Descriptions.ContainsKey(code!);
    }
}
