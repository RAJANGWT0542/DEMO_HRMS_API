using System;
using System.Globalization;

namespace HRManagement.API.Methods
{
    public static class SalarySlipMethods
    {
        public static string FormatAmount(object? value)
        {
            if (value == null)
                return "0.00";

            return Convert.ToDecimal(value)
                .ToString("N2", CultureInfo.InvariantCulture);
        }

        public static string FormatDate(object? value)
        {
            if (value == null)
                return "";

            if (DateTime.TryParse(
                value.ToString(),
                out var date))
            {
                return date.ToString("dd/MM/yyyy");
            }

            return value.ToString() ?? "";
        }
    }
}