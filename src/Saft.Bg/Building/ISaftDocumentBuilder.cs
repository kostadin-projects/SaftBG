using Saft.Bg.Schema;

namespace Saft.Bg.Building
{
    /// <summary>
    /// Builds a strongly-typed SAF-T <see cref="AuditFile"/> from clean, vendor-facing input,
    /// hiding the quirks of the generated schema model (element ordering, required nomenclatures,
    /// enum codes). This is the entry point a consuming ERP / accounting product programs against.
    /// </summary>
    public interface ISaftDocumentBuilder
    {
        /// <summary>Sets the document header. Returns the same builder for chaining.</summary>
        ISaftDocumentBuilder WithHeader(SaftHeaderInfo header);

        /// <summary>Adds a chart-of-accounts entry to the monthly master files. Returns the same builder.</summary>
        ISaftDocumentBuilder AddAccount(SaftAccount account);

        /// <summary>Adds a customer to the monthly master files. Returns the same builder.</summary>
        ISaftDocumentBuilder AddCustomer(SaftCustomer customer);

        /// <summary>Adds a supplier to the monthly master files. Returns the same builder.</summary>
        ISaftDocumentBuilder AddSupplier(SaftSupplier supplier);

        /// <summary>Adds a tax code to the monthly tax table. Returns the same builder.</summary>
        ISaftDocumentBuilder AddTaxCode(SaftTaxCode taxCode);

        /// <summary>Produces the assembled audit file.</summary>
        AuditFile Build();
    }
}
