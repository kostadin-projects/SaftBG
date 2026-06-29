using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Saft.Bg.Validation
{
    /// <summary>
    /// Runs several <see cref="ISaftValidator"/> strategies over the same document and merges their
    /// results (e.g. XSD schema validation + business rules). Composite pattern — adding a new
    /// validation strategy needs no change here (Open/Closed).
    /// </summary>
    public sealed class CompositeSaftValidator : ISaftValidator
    {
        private readonly IReadOnlyList<ISaftValidator> _validators;

        /// <summary>Creates a composite over the given validators (run in order).</summary>
        public CompositeSaftValidator(params ISaftValidator[] validators)
        {
            if (validators is null) throw new ArgumentNullException(nameof(validators));
            _validators = validators.ToList();
        }

        /// <inheritdoc />
        public SaftValidationResult Validate(Stream xml)
        {
            if (xml is null) throw new ArgumentNullException(nameof(xml));

            // Buffer once so every strategy can read from the start.
            byte[] buffer;
            using (var ms = new MemoryStream())
            {
                xml.CopyTo(ms);
                buffer = ms.ToArray();
            }

            var messages = new List<SaftValidationMessage>();
            foreach (var validator in _validators)
            {
                using (var copy = new MemoryStream(buffer, writable: false))
                {
                    messages.AddRange(validator.Validate(copy).Messages);
                }
            }

            return new SaftValidationResult(messages);
        }
    }
}
