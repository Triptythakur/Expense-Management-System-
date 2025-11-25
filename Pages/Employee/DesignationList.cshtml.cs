using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for listing all Designations.
    /// </summary>
    public class DesignationListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of designations.
        /// </summary>
        public List<Designation> DesignationList { get; set; }

        /// <summary>
        /// Handles GET requests for the page.
        /// Fetches all designations and logs the activity.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("Start execution of DesignationListModel.OnGet method.");

            IDataService obj = new EmployeeManger();

            Log.Debug("Calling GetAllDesignation from IDataService.");
            DesignationList = obj.GetAllDesignation();
            Log.Debug($"Retrieved {DesignationList.Count} designations.");

            Log.Debug("Completed execution of DesignationListModel.OnGet method.");
        }
    }
}

