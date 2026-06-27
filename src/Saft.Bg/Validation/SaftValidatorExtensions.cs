using System;
using System.IO;

namespace Saft.Bg.Validation
{
    /// <summary>
    /// Convenience helpers for <see cref="ISaftValidator"/>. Kept as extensions so the port stays
    /// minimal (Interface Segregation) while consumers get ergonomic overloads.
    /// </summary>
    public static class SaftValidatorExtensions
    {
        /// <summary>Validates the SAF-T document stored at <paramref name="xmlPath"/>.</summary>
        public static SaftValidationResult ValidateFile(this ISaftValidator validator, string xmlPath)
        {
            if (validator is null) throw new ArgumentNullException(nameof(validator));
            if (string.IsNullOrWhiteSpace(xmlPath)) throw new ArgumentException("Path must be provided.", nameof(xmlPath));

            using (var stream = File.OpenRead(xmlPath))
            {
                return validator.Validate(stream);
            }
        }
    }
}
