using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Expense_Management.CommanFunction
{
    public static class IHtmlHelpers
    {
        public static HtmlString DisplayEmployeeStatus(this IHtmlHelper helper, string status)
        {
            if (status == Constant.hrDepartment)
            {
                return new HtmlString($"<span class=\"badge bg-success\">{status}</span>");
            }
            else if(status == Constant.itDepartment)
            {
                return new HtmlString($"<span class=\"badge bg-info\">{status}</span>");
            }
            else if(status == Constant.salesDepartment)
            {
                return new HtmlString($"<span class=\"badge bg-warning\">{status}</span>");
            }
            else
            {
                return new HtmlString($"<span class=\"badge bg-danger\">{status}</span>");
            }

        }
        public static HtmlString DateUpdate(this IHtmlHelper helper, DateTime Date)
        {
            if (Date == DateTime.MinValue)
            {
                return new HtmlString(string.Empty);
            }
            else
            {
                return new HtmlString(Date.ToString("MMM dd, yyyy"));
            }
        }
        public static class DateHelper
        {
            public static bool TryParseDate(string dateString, out DateTime parsedDate)
            {
                string[] formats = { "yyyy-MM-dd", "MM/dd/yyyy", "dd/MM/yyyy" };
                return DateTime.TryParseExact(
                    dateString,
                    formats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out parsedDate
                );
            }
        }

    }
}
