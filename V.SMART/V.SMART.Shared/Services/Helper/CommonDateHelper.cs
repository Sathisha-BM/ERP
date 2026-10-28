using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Services.Helper
{
    public static class CommonDateHelper
    {
        public static DateTime? ParseDate(object? value)
        {
            if (value == null)
                return null;

            if (value is DateTime date)
                return date;

            string dateString = value.ToString()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            string[] formats =
            {
                "dd/MM/yyyy",
                "dd-MM-yyyy",
                "yyyy-MM-dd",
                "MM/dd/yyyy",
                "dd/MM/yyyy HH:mm:ss",
                "yyyy-MM-dd HH:mm:ss"
            };

            if (DateTime.TryParseExact(
                dateString,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate))
            {
                return parsedDate;
            }

            throw new FormatException($"Invalid date format: '{dateString}'.");
        }
    }
}
