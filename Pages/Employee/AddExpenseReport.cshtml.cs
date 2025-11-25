using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// PageModel class to add a new expense report.
    /// </summary>
    [BindProperties]
    public class AddExpenseReportModel : BaseModel
    {
        /// <summary>
        /// Department name associated with the report.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Description of the expense report.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        public string Description { get; set; }

        /// <summary>
        /// Title of the expense report.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// Expense items included in the report.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string ExpenseItems { get; set; }

        /// <summary>
        /// List of departments for selection.
        /// </summary>
        public List<string> DepartmentList { get; set; }

        /// <summary>
        /// Selected department value.
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Handles GET request and initializes department list and default status.
        /// </summary>
        public void OnGet()
        {
            DepartmentList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            Log.Debug("GET: AddExpenseReport page loaded.");
        }

        /// <summary>
        /// Handles POST request to add a new expense report.
        /// </summary>
        /// <returns>Redirects to ExpenseReportList page on success.</returns>
        public IActionResult OnPost()
        {
            ExpenseReport obj2 = new ExpenseReport();
            obj2.Department = Department;
            obj2.Title = Title;
            obj2.Description = Description;
            obj2.ExpenseItems = ExpenseItems;
            obj2.CreatedBy = "System";
            obj2.UpdatedBy = "System";
            obj2.CreatedOnUTC = DateTime.UtcNow;
            obj2.UpdatedOnUTC = DateTime.UtcNow;
            obj2.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            IDataService obj = new EmployeeManger();
            obj.AddReport(obj2);

            Log.Debug($"POST: ExpenseReport '{obj2.Title}' added by {obj2.CreatedBy}.");

            return RedirectToPage("ExpenseReportList");
        }
    }
}
