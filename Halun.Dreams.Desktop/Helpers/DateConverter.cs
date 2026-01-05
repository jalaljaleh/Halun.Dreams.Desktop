using System;
using System.Globalization;
using System.Text;

namespace Halun.Dreams.Desktop.Helpers
{
    public static class DateConverter
    {
        private static readonly PersianCalendar Persian = new PersianCalendar();
        private static readonly UmAlQuraCalendar Hijri = new UmAlQuraCalendar();

        // =========================
        // Persian helpers
        // =========================

        public static string NowToPersianDate()
        {
            var now = DateTime.Now;
            return $"{Persian.GetYear(now):0000}/{Persian.GetMonth(now):00}/{Persian.GetDayOfMonth(now):00}";
        }
        public static string NowToPersian24Hour()
        {
            var now = DateTime.Now;
            return $"{Persian.GetHour(now):00}:{Persian.GetMinute(now):00}";
        }
        public static bool TryParsePersian(string date, out DateTime result)
        {
            result = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(date)) return false;

            var sep = date.Contains("/") ? '/' : date.Contains("-") ? '-' : '\0';
            if (sep == '\0') return false;

            var p = date.Split(sep);
            if (p.Length != 3) return false;

            if (!int.TryParse(p[0], out int y)) return false;
            if (!int.TryParse(p[1], out int m)) return false;
            if (!int.TryParse(p[2], out int d)) return false;

            try
            {
                result = Persian.ToDateTime(y, m, d, 0, 0, 0, 0);
                return true;
            }
            catch { return false; }
        }

        // =========================
        // Hijri conversion
        // =========================

        public static string PersianToHijriString(string persianDate)
        {
            if (!TryParsePersian(persianDate, out var g))
                throw new ArgumentException("Invalid Persian date");

            return $"{Hijri.GetYear(g):0000}/{Hijri.GetMonth(g):00}/{Hijri.GetDayOfMonth(g):00}";
        }

        public static DateTime PersianToHijriDateTime(string persianDate)
        {
            if (!TryParsePersian(persianDate, out var g))
                throw new ArgumentException("Invalid Persian date");

            return g;
        }

        // =========================
        // Date difference
        // =========================

        public struct DateDifference
        {
            public int Years;
            public int Months;
            public int Days;

            public override string ToString()
                => $"{Years} سال و {Months} ماه و {Days} روز";
        }

        // --- Persian diff (correct)
        public static DateDifference DiffPersian(string from, string to)
        {
            if (!TryParsePersian(from, out var f))
                throw new ArgumentException("Invalid from date");
            if (!TryParsePersian(to, out var t))
                throw new ArgumentException("Invalid to date");

            return DiffWithCalendar(f, t, Persian);
        }

        // --- Hijri diff (correct)
        public static DateDifference DiffHijri(string fromPersian, string toPersian)
        {
            var f = PersianToHijriDateTime(fromPersian);
            var t = PersianToHijriDateTime(toPersian);

            return DiffWithCalendar(f, t, Hijri);
        }

        // =========================
        // Core calendar-aware diff
        // =========================

        private static DateDifference DiffWithCalendar(DateTime from, DateTime to, Calendar cal)
        {
            if (to < from) (from, to) = (to, from);

            int y1 = cal.GetYear(from);
            int m1 = cal.GetMonth(from);
            int d1 = cal.GetDayOfMonth(from);

            int y2 = cal.GetYear(to);
            int m2 = cal.GetMonth(to);
            int d2 = cal.GetDayOfMonth(to);

            int y = y2 - y1;
            int m = m2 - m1;
            int d = d2 - d1;

            if (d < 0)
            {
                m--;
                var prevMonth = cal.AddMonths(to, -1);
                d += cal.GetDaysInMonth(
                    cal.GetYear(prevMonth),
                    cal.GetMonth(prevMonth)
                );
            }

            if (m < 0)
            {
                m += cal.GetMonthsInYear(y2);
                y--;
            }

            return new DateDifference { Years = y, Months = m, Days = d };
        }

        // =========================
        // Relative string
        // =========================

        public static string ToRelativeString(this DateDifference diff, string perfix = "پیش")
        {
            if (diff.Years == 0 && diff.Months == 0 && diff.Days == 0)
                return "همین الان";

            var sb = new StringBuilder();
            if (diff.Years > 0) sb.Append($"{diff.Years} سال");
            if (diff.Months > 0)
            {
                if (sb.Length > 0) sb.Append(" و ");
                sb.Append($"{diff.Months} ماه");
            }
            if (diff.Days > 0)
            {
                if (sb.Length > 0) sb.Append(" و ");
                sb.Append($"{diff.Days} روز");
            }

            return sb + " " + perfix;
        }
    }
}
