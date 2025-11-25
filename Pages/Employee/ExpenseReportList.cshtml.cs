using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for displaying the list of expense reports.
    /// </summary>
    public class ExpenseReportListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of expense reports.
        /// </summary>
        public List<ExpenseReport> ReportList { get; set; }

        /// <summary>
        /// Handles the GET request and retrieves all expense reports.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("ExpenseReportListModel.OnGet started.");

            IDataService obj = new EmployeeManger();

            Log.Debug("Calling GetAllReport from IDataService.");
            ReportList = obj.GetAllReport();

            Log.Debug($"Retrieved {ReportList.Count} reports.");
            Log.Debug("ExpenseReportListModel.OnGet completed.");
        }
    }
}
