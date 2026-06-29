using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Saft.Bg.Nomenclatures
{
    /// <summary>
    /// The NRA standardized chart-of-accounts taxonomy (the codes a company's accounts are mapped to
    /// via <c>GroupingCode</c>). Loaded once from embedded data published by НАП.
    /// </summary>
    public static class NraAccounts
    {
        private const string ResourceName = "Saft.Bg.Nomenclatures.Data.nra-accounts.csv";

        private static readonly Lazy<IReadOnlyDictionary<string, string>> Accounts =
            new Lazy<IReadOnlyDictionary<string, string>>(Load);

        /// <summary>All known NRA account codes mapped to their Bulgarian description.</summary>
        public static IReadOnlyDictionary<string, string> All => Accounts.Value;

        /// <summary>True if <paramref name="code"/> is a known NRA account grouping code.</summary>
        public static bool IsKnown(string? code) => !string.IsNullOrEmpty(code) && Accounts.Value.ContainsKey(code!);

        /// <summary>Returns the description for an NRA account code, or <c>null</c> if unknown.</summary>
        public static string? GetDescription(string code)
            => code != null && Accounts.Value.TryGetValue(code, out var d) ? d : null;

        private static IReadOnlyDictionary<string, string> Load()
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            var assembly = typeof(NraAccounts).GetTypeInfo().Assembly;
            using (var stream = assembly.GetManifestResourceStream(ResourceName))
            {
                if (stream is null)
                {
                    throw new InvalidOperationException($"Embedded nomenclature resource '{ResourceName}' was not found.");
                }

                using (var reader = new StreamReader(stream))
                {
                    string? line;
                    var first = true;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (first) { first = false; continue; } // header row
                        if (line.Length == 0) { continue; }

                        // Code never contains a comma/quote; description is the remainder (CSV-quoted if needed).
                        int comma = line.IndexOf(',');
                        if (comma <= 0) { continue; }

                        var code = line.Substring(0, comma);
                        var description = Unquote(line.Substring(comma + 1));
                        result[code] = description;
                    }
                }
            }

            return result;
        }

        private static string Unquote(string value)
        {
            value = value.Trim();
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
            {
                value = value.Substring(1, value.Length - 2).Replace("\"\"", "\"");
            }

            return value;
        }
    }
}
