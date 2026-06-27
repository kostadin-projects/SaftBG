using System;

namespace Saft.Bg
{
    /// <summary>Lightweight argument guard helpers (keeps value-object constructors DRY).</summary>
    internal static class Guard
    {
        /// <summary>Throws if <paramref name="value"/> is null or whitespace; otherwise returns it.</summary>
        public static string NotNullOrWhiteSpace(string? value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value must be a non-empty string.", paramName);
            }

            return value!;
        }

        /// <summary>Throws if <paramref name="value"/> is null; otherwise returns it.</summary>
        public static T NotNull<T>(T? value, string paramName) where T : class
        {
            return value ?? throw new ArgumentNullException(paramName);
        }
    }
}
