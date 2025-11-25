using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor PageModel for displaying the list of Employee expense categories.
    /// </summary>
    public class ExpenseCategoryListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of employee expense categories.
        /// </summary>
        public List<Employees> EmployeetList { get; set; }

        /// <summary>
        /// Handles GET request to load all employee expense categories.
        /// </summary>
        public void OnGet()
        {
            IDataService obj = new EmployeeManger();

            // Normal debug log
            Log.Debug("Calling list OnGet method to retrieve all employee expense categories.");

            // Audit log (You can replace this with actual audit log mechanism if available)
            Log.Info("AUDIT: User fetched the list of expense categories.");

            EmployeetList = obj.GetAll();

            // Normal debug log
            Log.Debug("Executed list OnGet method successfully. Total records fetched: " + EmployeetList.Count);

            // Audit log
            Log.Info("AUDIT: Fetched " + EmployeetList.Count + " records from employee expense categories.");
        }
    }
}
