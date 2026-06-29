namespace Saft.Bg.Building
{
    /// <summary>A line on a sales invoice (maps to a SAF-T <c>Invoice/InvoiceLine</c>).</summary>
    public sealed class SaftInvoiceLine
    {
        /// <summary>Creates an invoice line.</summary>
        /// <param name="lineNumber">Line number.</param>
        /// <param name="accountId">Revenue/cost account the line posts to.</param>
        /// <param name="productCode">Product code.</param>
        /// <param name="productDescription">Product description.</param>
        /// <param name="goodsServicesId">Goods/services classification id.</param>
        /// <param name="quantity">Quantity.</param>
        /// <param name="unitOfMeasure">Invoice unit of measure.</param>
        /// <param name="unitPrice">Unit price.</param>
        /// <param name="lineAmount">Net line amount.</param>
        /// <param name="taxType">NRA tax type code.</param>
        /// <param name="taxCode">NRA tax code.</param>
        /// <param name="taxAmount">Tax amount for the line.</param>
        public SaftInvoiceLine(
            string lineNumber,
            string accountId,
            string productCode,
            string productDescription,
            string goodsServicesId,
            decimal quantity,
            string unitOfMeasure,
            decimal unitPrice,
            decimal lineAmount,
            string taxType,
            string taxCode,
            decimal taxAmount)
        {
            LineNumber = Guard.NotNullOrWhiteSpace(lineNumber, nameof(lineNumber));
            AccountId = Guard.NotNullOrWhiteSpace(accountId, nameof(accountId));
            ProductCode = Guard.NotNullOrWhiteSpace(productCode, nameof(productCode));
            ProductDescription = Guard.NotNullOrWhiteSpace(productDescription, nameof(productDescription));
            GoodsServicesId = Guard.NotNullOrWhiteSpace(goodsServicesId, nameof(goodsServicesId));
            Quantity = quantity;
            UnitOfMeasure = Guard.NotNullOrWhiteSpace(unitOfMeasure, nameof(unitOfMeasure));
            UnitPrice = unitPrice;
            LineAmount = lineAmount;
            TaxType = Guard.NotNullOrWhiteSpace(taxType, nameof(taxType));
            TaxCode = Guard.NotNullOrWhiteSpace(taxCode, nameof(taxCode));
            TaxAmount = taxAmount;
        }

        /// <summary>Line number.</summary>
        public string LineNumber { get; }

        /// <summary>Account the line posts to.</summary>
        public string AccountId { get; }

        /// <summary>Product code.</summary>
        public string ProductCode { get; }

        /// <summary>Product description.</summary>
        public string ProductDescription { get; }

        /// <summary>Goods/services classification id.</summary>
        public string GoodsServicesId { get; }

        /// <summary>Quantity.</summary>
        public decimal Quantity { get; }

        /// <summary>Invoice unit of measure.</summary>
        public string UnitOfMeasure { get; }

        /// <summary>Unit price.</summary>
        public decimal UnitPrice { get; }

        /// <summary>Net line amount.</summary>
        public decimal LineAmount { get; }

        /// <summary>NRA tax type code.</summary>
        public string TaxType { get; }

        /// <summary>NRA tax code.</summary>
        public string TaxCode { get; }

        /// <summary>Tax amount for the line.</summary>
        public decimal TaxAmount { get; }
    }
}
