using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Saft.Bg.Building
{
    /// <summary>
    /// A journal grouping a set of entries (maps to a SAF-T <c>GeneralLedgerEntries/Journal</c>).
    /// </summary>
    public sealed class SaftJournal
    {
        /// <summary>Creates a journal.</summary>
        /// <param name="journalId">Journal identifier.</param>
        /// <param name="description">Journal description.</param>
        /// <param name="type">Journal type.</param>
        /// <param name="entries">The journal entries (at least one).</param>
        public SaftJournal(string journalId, string description, string type, IEnumerable<SaftJournalEntry> entries)
        {
            JournalId = Guard.NotNullOrWhiteSpace(journalId, nameof(journalId));
            Description = Guard.NotNullOrWhiteSpace(description, nameof(description));
            Type = Guard.NotNullOrWhiteSpace(type, nameof(type));
            Entries = new ReadOnlyCollection<SaftJournalEntry>(
                Guard.NotNull(entries, nameof(entries)).ToList());
            if (Entries.Count == 0)
            {
                throw new ArgumentException("A journal needs at least one entry.", nameof(entries));
            }
        }

        /// <summary>Journal identifier.</summary>
        public string JournalId { get; }

        /// <summary>Journal description.</summary>
        public string Description { get; }

        /// <summary>Journal type.</summary>
        public string Type { get; }

        /// <summary>The journal entries.</summary>
        public IReadOnlyList<SaftJournalEntry> Entries { get; }
    }
}
