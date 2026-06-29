namespace Saft.Bg.Building
{
    /// <summary>A product or service (maps to a SAF-T <c>Products/Product</c> entry).</summary>
    public sealed class SaftProduct
    {
        /// <summary>Creates a product.</summary>
        /// <param name="productCode">The product code in the company's system.</param>
        /// <param name="goodsServicesId">Goods/services classification id.</param>
        /// <param name="productGroup">Product group.</param>
        /// <param name="description">Product description.</param>
        /// <param name="commodityCode">Commodity / CN classification code.</param>
        /// <param name="unitOfMeasureBase">Base unit of measure (e.g. "бр").</param>
        public SaftProduct(
            string productCode,
            string goodsServicesId,
            string productGroup,
            string description,
            string commodityCode,
            string unitOfMeasureBase)
        {
            ProductCode = Guard.NotNullOrWhiteSpace(productCode, nameof(productCode));
            GoodsServicesId = Guard.NotNullOrWhiteSpace(goodsServicesId, nameof(goodsServicesId));
            ProductGroup = Guard.NotNullOrWhiteSpace(productGroup, nameof(productGroup));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            CommodityCode = Guard.NotNullOrWhiteSpace(commodityCode, nameof(commodityCode));
            UnitOfMeasureBase = Guard.NotNullOrWhiteSpace(unitOfMeasureBase, nameof(unitOfMeasureBase));
        }

        /// <summary>The product code in the company's system.</summary>
        public string ProductCode { get; }

        /// <summary>Goods/services classification id.</summary>
        public string GoodsServicesId { get; }

        /// <summary>Product group.</summary>
        public string ProductGroup { get; }

        /// <summary>Product description.</summary>
        public string Description { get; }

        /// <summary>Commodity / CN classification code.</summary>
        public string CommodityCode { get; }

        /// <summary>Base unit of measure.</summary>
        public string UnitOfMeasureBase { get; }
    }
}
