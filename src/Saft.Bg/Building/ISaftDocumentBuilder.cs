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

        /// <summary>Adds a unit of measure to the monthly UOM table. Returns the same builder.</summary>
        ISaftDocumentBuilder AddUnitOfMeasure(SaftUnitOfMeasure unitOfMeasure);

        /// <summary>Adds a product to the monthly products table. Returns the same builder.</summary>
        ISaftDocumentBuilder AddProduct(SaftProduct product);

        /// <summary>Adds a general-ledger journal (with its entries) to the monthly document. Returns the same builder.</summary>
        ISaftDocumentBuilder AddJournal(SaftJournal journal);

        /// <summary>Adds a line to the corresponding-accounts report. Returns the same builder.</summary>
        ISaftDocumentBuilder AddCorrespondingAccount(SaftCorrespondingAccount correspondingAccount);

        /// <summary>Adds a sales invoice to the monthly source documents. Returns the same builder.</summary>
        ISaftDocumentBuilder AddSalesInvoice(SaftInvoice invoice);

        /// <summary>Adds a purchase invoice to the monthly source documents. Returns the same builder.</summary>
        ISaftDocumentBuilder AddPurchaseInvoice(SaftInvoice invoice);

        /// <summary>Adds a payment to the monthly source documents. Returns the same builder.</summary>
        ISaftDocumentBuilder AddPayment(SaftPayment payment);

        /// <summary>Produces the assembled audit file.</summary>
        AuditFile Build();
    }
}
