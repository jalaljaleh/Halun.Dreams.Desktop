using System;
using System.Globalization;
using System.Text;

namespace Halun.Dreams.Desktop.Helpers
{
    public readonly record struct DateDifference(int Years, int Months, int Days)
    {
        public override string ToString() => $"{Years} سال و {Months} ماه و {Days} روز";

        public string ToRelativeString(string suffix = "پیش")
        {
            if (Years == 0 && Months == 0 && Days == 0) return "امروز";

            var sb = new StringBuilder();
            if (Years > 0) sb.Append($"{Years} سال");

            if (Months > 0)
            {
                if (sb.Length > 0) sb.Append(" و ");
                sb.Append($"{Months} ماه");
            }

            if (Days > 0)
            {
                if (sb.Length > 0) sb.Append(" و ");
                sb.Append($"{Days} روز");
            }

            return sb.Append(' ').Append(suffix).ToString();
        }
    }

    public static class DateConverter
    {
        private static readonly PersianCalendar Persian = new();
        private static readonly UmAlQuraCalendar Hijri = new();

        #region Persian Extensions

        /// <summary>
        /// Formats a DateTime to a Persian string (yyyy/MM/dd).
        /// </summary>
        public static string ToPersianString(this DateTime date, string separator = "/")
        {
            return $"{Persian.GetYear(date):0000}{separator}{Persian.GetMonth(date):00}{separator}{Persian.GetDayOfMonth(date):00}";
        }

        /// <summary>
        /// Parses a Persian date string (yyyy/MM/dd or yyyy-MM-dd) into a DateTime object.
        /// Uses Span for high-performance, allocation-free parsing.
        /// </summary>
        public static bool TryParsePersian(string? dateText, out DateTime result)
        {
            result = default;
            if (string.IsNullOrWhiteSpace(dateText)) return false;

            ReadOnlySpan<char> span = dateText.AsSpan().Trim();

            // Expected format: YYYY/MM/DD (at least 8-10 chars)
            int firstSep = span.IndexOfAny('/', '-');
            int lastSep = span.LastIndexOfAny('/', '-');

            if (firstSep <= 0 || lastSep <= firstSep) return false;

            try
            {
                if (!int.TryParse(span[..firstSep], out int year)) return false;
                if (!int.TryParse(span[(firstSep + 1)..lastSep], out int month)) return false;
                if (!int.TryParse(span[(lastSep + 1)..], out int day)) return false;

                result = Persian.ToDateTime(year, month, day, 0, 0, 0, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Hijri Extensions

        /// <summary>
        /// Converts a Persian date string directly to a Hijri date string.
        /// </summary>
        public static string PersianToHijriString(string persianDate, string separator = "/")
        {
            if (!TryParsePersian(persianDate, out var dt))
                throw new ArgumentException("Invalid Persian date format.");

            return $"{Hijri.GetYear(dt):0000}{separator}{Hijri.GetMonth(dt):00}{separator}{Hijri.GetDayOfMonth(dt):00}";
        }

        #endregion

        #region Calculations

        /// <summary>
        /// Calculates difference between two Persian dates.
        /// </summary>
        public static DateDifference GetPersianDiff(string fromPersian, string toPersian)
        {
            if (!TryParsePersian(fromPersian, out var f) || !TryParsePersian(toPersian, out var t))
                throw new ArgumentException("One or both Persian dates are invalid.");

            return GetDiff(f, t, Persian);
        }

        /// <summary>
        /// Core logic to calculate Year/Month/Day difference based on a specific calendar.
        /// </summary>
        public static DateDifference GetDiff(DateTime start, DateTime end, Calendar calendar)
        {
            if (end < start) (start, end) = (end, start);

            int years = calendar.GetYear(end) - calendar.GetYear(start);
            int months = calendar.GetMonth(end) - calendar.GetMonth(start);
            int days = calendar.GetDayOfMonth(end) - calendar.GetDayOfMonth(start);

            if (days < 0)
            {
                months--;
                // Calculate days by looking at the previous month length
                var prevMonth = calendar.AddMonths(end, -1);
                days += calendar.GetDaysInMonth(calendar.GetYear(prevMonth), calendar.GetMonth(prevMonth));
            }

            if (months < 0)
            {
                years--;
                months += calendar.GetMonthsInYear(calendar.GetYear(end));
            }

            return new DateDifference(years, months, days);
        }

        #endregion
    }
}