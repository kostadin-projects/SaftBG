using System;

namespace Saft.Bg.Building
{
    /// <summary>
    /// The period a SAF-T file covers, expressed as month + year (maps to the SAF-T
    /// <c>SelectionCriteria</c> PeriodStart/PeriodEnd fields). A monthly file covers a single month.
    /// </summary>
    public sealed class SaftReportingPeriod
    {
        /// <summary>Creates a period spanning <paramref name="startMonth"/>/<paramref name="startYear"/>
        /// through <paramref name="endMonth"/>/<paramref name="endYear"/>.</summary>
        public SaftReportingPeriod(int startYear, int startMonth, int endYear, int endMonth)
        {
            StartYear = ValidYear(startYear, nameof(startYear));
            StartMonth = ValidMonth(startMonth, nameof(startMonth));
            EndYear = ValidYear(endYear, nameof(endYear));
            EndMonth = ValidMonth(endMonth, nameof(endMonth));
        }

        /// <summary>Creates a period covering a single month.</summary>
        public static SaftReportingPeriod Month(int year, int month) => new SaftReportingPeriod(year, month, year, month);

        /// <summary>First year of the period.</summary>
        public int StartYear { get; }

        /// <summary>First month (1-12) of the period.</summary>
        public int StartMonth { get; }

        /// <summary>Last year of the period.</summary>
        public int EndYear { get; }

        /// <summary>Last month (1-12) of the period.</summary>
        public int EndMonth { get; }

        private static int ValidMonth(int month, string paramName)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(paramName, month, "Month must be between 1 and 12.");
            }

            return month;
        }

        private static int ValidYear(int year, string paramName)
        {
            if (year < 2000 || year > 2100)
            {
                throw new ArgumentOutOfRangeException(paramName, year, "Year is outside the supported range.");
            }

            return year;
        }
    }
}
