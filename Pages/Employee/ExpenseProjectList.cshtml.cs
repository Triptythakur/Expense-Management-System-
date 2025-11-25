using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for displaying the list of expense projects.
    /// </summary>
    public class ExpenseProjectListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of expense projects.
        /// </summary>
        public List<ExpenseProject> ExpenseProjectList { get; set; }

        /// <summary>
        /// Handles the GET request and retrieves all expense projects.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("ExpenseProjectListModel.OnGet started.");

            IDataService obj = new EmployeeManger();

            Log.Debug("Calling GetAllProject from IDataService.");
            ExpenseProjectList = obj.GetAllProject();

            Log.Debug($"Retrieved {ExpenseProjectList.Count} projects.");
            Log.Debug("ExpenseProjectListModel.OnGet completed.");
        }
    }
}
