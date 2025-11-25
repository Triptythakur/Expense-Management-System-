using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for displaying the list of employees.
    /// </summary>
    [BindProperties]
    public class EmployeeListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of employees.
        /// </summary>
        public List<EmployeeInfo> EmployeeList { get; set; }

        /// <summary>
        /// Handles the GET request and retrieves the list of employees.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("EmployeeListModel.OnGet started.");

            IDataService obj = new EmployeeManger();

            Log.Debug("Calling GetAllEmployee from IDataService.");
            EmployeeList = obj.GetAllEmployee();

            Log.Debug($"Retrieved {EmployeeList.Count} employees.");
            Log.Debug("EmployeeListModel.OnGet completed.");
        }
    }
}

