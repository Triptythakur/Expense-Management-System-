using System.ComponentModel.DataAnnotations;
using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for updating and deleting expense project data.
    /// </summary>
    [BindProperties(SupportsGet = true)]
    public class UpdatedExpenseProjectModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the department name of the project.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the description of the project.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the title of the project.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the list of departments.
        /// </summary>
        public List<string> DepartmentList { get; set; }

        /// <summary>
        /// Gets or sets the selected status.
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets the project ID.
        /// </summary>
        public int ProjectId { get; set; }

        /// <summary>
        /// Handles GET request to load project data.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("UpdatedExpenseProjectModel.OnGet started.");

            DepartmentList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            IDataService obj3 = new EmployeeManger();
            ExpenseProject s = obj3.GetByProjectId(ProjectId);
            Department = s.Department;
            Title = s.Title;
            Description = s.Description;

            Log.Debug($"Loaded project data for ID: {ProjectId}");
            Log.Debug("UpdatedExpenseProjectModel.OnGet completed.");
        }

        /// <summary>
        /// Handles POST request to update the project.
        /// </summary>
        /// <returns>Redirects to the project list page.</returns>
        public IActionResult OnPost()
        {
            Log.Debug("UpdatedExpenseProjectModel.OnPost started.");

            IDataService obj4 = new EmployeeManger();
            ExpenseProject obj = obj4.GetByProjectId(ProjectId);
            if (obj == null)
            {
                Log.Debug($"No project found with ID: {ProjectId}. Redirecting.");
                return Redirect("ExpenseProjectList");
            }

            obj.Department = Department;
            obj.Title = Title;
            obj.Description = Description;
            obj.UpdatedBy = "System";
            obj.UpdatedOnUTC = DateTime.UtcNow;
            obj.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            obj4.UpdateProject(obj);
            Log.Debug($"Project updated for ID: {ProjectId}");

            Success(Message.UpdateMessage);
            return RedirectToPage("ExpenseProjectList");
        }

        /// <summary>
        /// Handles GET request to delete a project by ID.
        /// </summary>
        /// <param name="ProjectId">The ID of the project to delete.</param>
        /// <returns>Redirects to the project list page after deletion.</returns>
        public IActionResult OnGetDelete(int ProjectId)
        {
            Log.Debug($"UpdatedExpenseProjectModel.OnGetDelete started for ProjectId: {ProjectId}");

            IDataService obj5 = new EmployeeManger();
            obj5.DeleteProject(ProjectId);

            Log.Debug($"Deleted project with ID: {ProjectId}");
            Success(Message.EmployeeDeletedSucessFully);

            return RedirectToPage("ExpenseProjectList");
        }
    }
}

