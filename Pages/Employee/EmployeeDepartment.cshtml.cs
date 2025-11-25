using System.ComponentModel.DataAnnotations;
using CoreLayer.BussinessObject;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CoreLayer.Service;
using ProjectServiceLayer.Service;
using System.Reflection.Metadata;
using Expense_Management.CommanFunction;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for adding a new employee department.
    /// </summary>
    [BindProperties]
    public class EmployeeDepartmentModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department_Name { get; set; }
        public string Selected { get; set; }
        public List<string> StatusList { get; set; }

        /// <summary>
        /// Gets or sets the description of the department.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        [StringLength(100, ErrorMessage = "Name must be smaller than 20")]
        public string Description { get; set; }
        public string Head { get; set; }

        /// <summary>
        /// Handles GET requests for the page.
        /// </summary>
        public void OnGet()
        {
            StatusList = AppCode.SelectDepartement();
            Selected = CommanFunction.Constant.Active;

            Log.Debug("EmployeeDepartmentModel.OnGet called.");
        }

        /// <summary>
        /// Handles POST requests to add a new department.
        /// </summary>
        /// <returns>Redirects to the DepartmentList page upon success.</returns>
        public IActionResult OnPost()
        {
            Log.Debug("EmployeeDepartmentModel.OnPost started.");

            Department obj2 = new Department();
            obj2.Department_Name = Department_Name;
            obj2.Description = Description;
            obj2.Head = Head;
            obj2.CreatedBy = "System";
            obj2.UpdatedBy = "System";
            obj2.CreatedOnUTC = DateTime.UtcNow;
            obj2.UpdatedOnUTC = DateTime.UtcNow;
            obj2.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            Log.Debug("Department object created with name: " + Department_Name);

            IDataService obj = new EmployeeManger();
            Log.Debug("Calling AddDepartment from IDataService.");
            obj.AddDepartment(obj2);

            Log.Debug("Department added successfully. Redirecting to DepartmentList.");
            return RedirectToPage("DepartmentList");
        }
    }
}
