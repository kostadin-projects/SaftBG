namespace Saft.Bg.Building
{
    /// <summary>A unit of measure (maps to a SAF-T <c>UOMTable/UOMTableEntry</c>).</summary>
    public sealed class SaftUnitOfMeasure
    {
        /// <summary>Creates a unit of measure.</summary>
        /// <param name="unitOfMeasure">The unit code (e.g. "бр", "кг").</param>
        /// <param name="description">Human-readable description.</param>
        public SaftUnitOfMeasure(string unitOfMeasure, string description)
        {
            UnitOfMeasure = Guard.NotNullOrWhiteSpace(unitOfMeasure, nameof(unitOfMeasure));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
        }

        /// <summary>The unit code.</summary>
        public string UnitOfMeasure { get; }

        /// <summary>Human-readable description.</summary>
        public string Description { get; }
    }
}
