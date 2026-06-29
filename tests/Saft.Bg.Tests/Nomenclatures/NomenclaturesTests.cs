using System;
using Saft.Bg.Building;
using Saft.Bg.Nomenclatures;
using Xunit;

namespace Saft.Bg.Tests.Nomenclatures;

public sealed class NomenclaturesTests
{
    [Fact]
    public void Nra_accounts_load_from_embedded_resource()
    {
        Assert.True(NraAccounts.All.Count > 300);
        Assert.True(NraAccounts.IsKnown("501"));
        Assert.Equal("Каса в местна валута", NraAccounts.GetDescription("501"));
        Assert.False(NraAccounts.IsKnown("9999"));
    }

    [Fact]
    public void Account_with_unknown_grouping_code_is_rejected()
    {
        var ex = Assert.Throws<ArgumentException>(() => new SaftAccount(
            "X1", "Some account", "X1", groupingCategory: "AS", groupingCode: "9999", SaftAccountType.Active));
        Assert.Contains("NRA account grouping code", ex.Message);
    }

    [Fact]
    public void Account_with_known_grouping_code_is_accepted()
    {
        var account = new SaftAccount("501", "Каса", "501", "AS", "501", SaftAccountType.Active);
        Assert.Equal("501", account.GroupingCode);
    }

    [Fact]
    public void Invoice_types_nomenclature_is_validated()
    {
        Assert.True(NraInvoiceTypes.IsKnown(NraInvoiceTypes.CreditNote));
        Assert.False(NraInvoiceTypes.IsKnown("99"));
    }

    [Fact]
    public void Invoice_with_unknown_type_is_rejected()
    {
        var ex = Assert.Throws<ArgumentException>(() => new SaftInvoice(
            "1", "C1", "Customer", new SaftAddress("s", "1", "София", "1000"),
            "411", new DateTime(2026, 1, 1), invoiceType: "99", "src", "T1",
            new[] { new SaftInvoiceLine("1", "702", "P", "d", "1", 1m, "бр", 10m, 10m, "ДДС", "0", 0m) }));
        Assert.Contains("invoice-type", ex.Message);
    }

    [Fact]
    public void Vat_tax_types_nomenclature_is_validated()
    {
        Assert.True(NraVatTaxTypes.IsKnown(NraVatTaxTypes.VatRegistered));
        Assert.False(NraVatTaxTypes.IsKnown("000000"));
    }

    [Fact]
    public void Payment_methods_nomenclature_is_validated()
    {
        Assert.True(NraPaymentMethods.IsKnown(NraPaymentMethods.Cashless));
        Assert.False(NraPaymentMethods.IsKnown("BANK"));
    }

    [Fact]
    public void Payment_with_unknown_method_is_rejected()
    {
        var ex = Assert.Throws<ArgumentException>(() => new SaftPayment(
            "PAY-1", "T1", paymentMethod: "BANK", new DateTime(2026, 1, 1),
            "src", "501", 100m, isDebit: true, "Плащане"));
        Assert.Contains("payment-method", ex.Message);
    }
}
