using System.Globalization;

namespace TeamLongestPeriod.Server.Services
{
    public static class DateParsing
    {
        private static readonly string[] Formats =
        {
            "yyyy-MM-dd","yyyy/MM/dd","yyyy.MM.dd","yyyyMMdd",
            "dd-MM-yyyy","dd/MM/yyyy","dd.MM.yyyy",
            "MM-dd-yyyy","MM/dd/yyyy","MM.dd.yyyy",
            "d-M-yyyy","d/M/yyyy","d.M.yyyy","M/d/yyyy","M.d.yyyy"
        };

        public static bool TryParseFlexible(string? value, out DateTime dt)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Equals("NULL", StringComparison.OrdinalIgnoreCase))
            {
                dt = DateTime.Today;
                return true;
            }

            if (DateTime.TryParseExact(value.Trim(), Formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt))
                return true;

            return DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt);
        }
    }
}
