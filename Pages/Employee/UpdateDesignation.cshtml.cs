using CoreLayer.BussinessObject;
using CoreLayer.Service;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;
using Expense_Management.CommanFunction;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for updating and deleting designations.
    /// </summary>
    [BindProperties(SupportsGet = true)]
    public class UpdateDesignationModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the department name for the designation.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the salary range for the designation.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Salery")]
        public string SalaryRange { get; set; }

        /// <summary>
        /// Gets or sets the title of the designation.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the list of designations.
        /// </summary>
        public List<string> DesignationList { get; set; }

        /// <summary>
        /// Gets or sets the selected status (e.g., Active).
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets the designation ID.
        /// </summary>
        public int DesignationID { get; set; }

        /// <summary>
        /// Handles GET requests to fetch the designation by ID and populate the form.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("UpdateDesignationModel.OnGet started.");

            DesignationList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            IDataService obj3 = new EmployeeManger();
            Designation s = obj3.GetByDesignationId(DesignationID);

            Department = s.Department;
            Title = s.Title;
            SalaryRange = s.SalaryRange;

            Log.Debug($"Fetched designation details for ID: {DesignationID}");
            Log.Debug("UpdateDesignationModel.OnGet completed.");
        }

        /// <summary>
        /// Handles POST requests to update the designation information.
        /// </summary>
        /// <returns>Redirects to the DesignationList page after update.</returns>
        public IActionResult OnPost()
        {
            Log.Debug("UpdateDesignationModel.OnPost started.");

            IDataService obj4 = new EmployeeManger();
            Designation obj = obj4.GetByDesignationId(DesignationID);
            if (obj == null)
            {
                Log.Debug($"No designation found with ID: {DesignationID}. Redirecting.");
                return Redirect("DepartmentList");
            }

            obj.Department = Department;
            obj.Title = Title;
            obj.SalaryRange = SalaryRange;
            obj.UpdatedBy = "System";
            obj.UpdatedOnUTC = DateTime.UtcNow;
            obj.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            obj4.UpdateDesignation(obj);

            Log.Debug($"Updated designation with ID: {DesignationID}");
            Success(Message.UpdateMessage);

            return RedirectToPage("DesignationList");
        }

        /// <summary>
        /// Handles GET requests to delete the designation by ID.
        /// </summary>
        /// <param name="DesignationID">The ID of the designation to delete.</param>
        /// <returns>Redirects to the DepartmentList page after deletion.</returns>
        public IActionResult OnGetDelete(int DesignationID)
        {
            Log.Debug($"UpdateDesignationModel.OnGetDelete started for ID: {DesignationID}");

            IDataService obj5 = new EmployeeManger();
            obj5.DeleteDesignation(DesignationID);

            Log.Debug($"Deleted designation with ID: {DesignationID}");
            Success(Message.EmployeeDeletedSucessFully);

            return RedirectToPage("DesignationList");
        }
    }
}
