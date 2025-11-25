using System.ComponentModel.DataAnnotations;
using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;
using DataLayer;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for updating and deleting department information.
    /// </summary>
    [BindProperties(SupportsGet = true)]
    public class UpdateDepartmentModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the department name.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department_Name { get; set; }

        /// <summary>
        /// Gets or sets the department description.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        [StringLength(100, ErrorMessage = "Name must be smaller than 20")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the department ID.
        /// </summary>
        public int Department_ID { get; set; }
        public string Selected { get; set; }
        public List<string> StatusList { get; set; }
        public string Head { get; set; }

        /// <summary>
        /// Handles GET requests to fetch department details by ID.
        /// </summary>
        public void OnGet()
        {
            StatusList = AppCode.SelectDepartement();
            Selected = Constant.Active;
            Log.Debug("UpdateDepartmentModel.OnGet started.");

            IDataService obj3 = new EmployeeManger();
            Department s = obj3.GetByDepartmentId(Department_ID);
            Department_Name = s.Department_Name;
            Description = s.Description;
            Department_ID = s.Department_ID;
            Head = s.Head;
            Log.Debug($"Fetched department with ID: {Department_ID}");
            Log.Debug("UpdateDepartmentModel.OnGet completed.");
        }

        /// <summary>
        /// Handles POST requests to update department information.
        /// </summary>
        /// <returns>Redirects to the department list page after update.</returns>
        public IActionResult OnPost()
        {
            Log.Debug("UpdateDepartmentModel.OnPost started.");

            IDataService obj4 = new EmployeeManger();
            Department obj = obj4.GetByDepartmentId(Department_ID);
            if (obj == null)
            {
                Log.Debug($"No department found with ID: {Department_ID}. Redirecting.");
                return Redirect("DepartmentList");
            }

            obj.Department_Name = Department_Name;
            obj.Description = Description;
            obj.Department_Name = Department_Name;
            obj.Head = Head;
            obj.Department_ID = Department_ID;
            obj.UpdatedBy = "System";
            obj.UpdatedOnUTC = DateTime.UtcNow;
            obj.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            Log.Debug($"Updating department with ID: {Department_ID}");
            obj4.UpdateDepartment(obj);

            Log.Debug("Department update successful.");
            Success(Message.UpdateMessage);

            return RedirectToPage("DepartmentList");
        }

        /// <summary>
        /// Handles GET requests to delete a department by ID.
        /// </summary>
        /// <param name="Department_ID">The ID of the department to delete.</param>
        /// <returns>Redirects to the department list page after deletion.</returns>
        public IActionResult OnGetDelete(int Department_ID)
        {
            Log.Debug($"UpdateDepartmentModel.OnGetDelete started for ID: {Department_ID}");

            IDataService obj5 = new EmployeeManger();
            obj5.DeleteDepartment(Department_ID);

            Log.Debug("Department deleted successfully.");
            Success(Message.EmployeeDeletedSucessFully);

            return RedirectToPage("DepartmentList");
        }
    }
}
