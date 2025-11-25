using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using NLog;


namespace Expense_Management.Pages
{
    public class BaseModel : PageModel
    {
        protected static readonly Logger Log = LogManager.GetCurrentClassLogger();


        public void Success(string success)
        {
            TempData["Message"] = success;
        }
        public void Warning(string warn)
        {
            TempData["ErrorMessage"] = warn;
        }
    }
}
