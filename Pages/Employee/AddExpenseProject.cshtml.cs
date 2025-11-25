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
    /// PageModel class to add a new Expense Project.
    /// </summary>
    [BindProperties]
    public class AddExpenseProjectModel : BaseModel
    {
        /// <summary>
        /// Department name associated with the expense project.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Description of the expense project.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        public string Description { get; set; }

        /// <summary>
        /// Title of the expense project.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// List of departments for dropdown.
        /// </summary>
        public List<string> DepartmentList { get; set; }

        /// <summary>
        /// Selected department value.
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Handles GET request to load department dropdown.
        /// </summary>
        public void OnGet()
        {
            DepartmentList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            Log.Debug("GET: AddExpenseProject page loaded.");
        }

        /// <summary>
        /// Handles POST request to save the new expense project.
        /// </summary>
        /// <returns>Redirects to ExpenseProjectList page upon successful submission.</returns>
        public IActionResult OnPost()
        {
            ExpenseProject obj2 = new ExpenseProject();
            obj2.Department = Department;
            obj2.Title = Title;
            obj2.Description = Description;
            obj2.CreatedBy = "System";
            obj2.UpdatedBy = "System";
            obj2.CreatedOnUTC = DateTime.UtcNow;
            obj2.UpdatedOnUTC = DateTime.UtcNow;
            obj2.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            IDataService obj = new EmployeeManger();
            obj.AddProject(obj2);

            Log.Debug($"POST: ExpenseProject '{obj2.Title}' added by {obj2.CreatedBy}.");

            return RedirectToPage("ExpenseProjectList");
        }
    }
}

