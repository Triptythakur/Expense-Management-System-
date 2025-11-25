using System.ComponentModel.DataAnnotations;
using CoreLayer;
using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;
using static Expense_Management.CommanFunction.IHtmlHelpers;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for updating and deleting employee data.
    /// </summary>
    [BindProperties]
    public class UpdateEmployeeModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the employee name.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the employee email.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Email")]
        [EmailAddress(ErrorMessage = " Enter Valid Email")]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the course or item list.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Course")]
        public List<string> Item { get; set; }

        /// <summary>
        /// Gets or sets the selected status.
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets the employee department.
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the list of possible statuses or departments.
        /// </summary>
        public List<string> StatusList { get; set; }

        /// <summary>
        /// Gets or sets the uploaded profile picture.
        /// </summary>
        public IFormFile ProfilePic { get; set; }

        /// <summary>
        /// Gets or sets the employee ID.
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Handles GET request to load employee data.
        /// </summary>
        /// <param name="EmployeeId">The employee ID.</param>
        [Required]
        public string DOB { get; set; }
        [Required]
        public string Phone { get; set; }
        private readonly IWebHostEnvironment _env;

        public UpdateEmployeeModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnGet(int EmployeeId)
        {
            Log.Debug($"UpdateEmployeeModel.OnGet started for EmployeeId: {EmployeeId}");

            StatusList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            IDataService obj3 = new EmployeeManger();
            EmployeeInfo s = obj3.GetByEmployeeId(EmployeeId);
            Name = s.Name;
            Email = s.Email;
            Department = s.Department;
            EmployeeId = s.EmployeeId;
            Phone = s.Phone;

            Log.Debug($"Employee data loaded for ID: {EmployeeId}");
        }

        /// <summary>
        /// Handles POST request to update employee information.
        /// </summary>
        /// <returns>Redirects to employee list page.</returns>
        public IActionResult OnPost()
        {
            Log.Debug($"UpdateEmployeeModel.OnPost started for EmployeeId: {EmployeeId}");

            IDataService obj4 = new EmployeeManger();
            EmployeeInfo obj = obj4.GetByEmployeeId(EmployeeId);
            if (obj == null)
            {
                Log.Debug($"No employee found with ID: {EmployeeId}. Redirecting.");
                return Redirect("List");
            }

            obj.Name = Name;
            obj.Email = Email;
            obj.Department = Department;
            obj.EmployeeId = EmployeeId;
            obj.UpdatedBy = "System";
            obj.UpdatedOnUTC = DateTime.UtcNow;
            obj.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            obj.Phone = Phone;
           

          
            if (ProfilePic != null && ProfilePic.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "ProfilePics");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder); // Ensure directory exists
                }

                string fileName = $"{Guid.NewGuid()}_{ProfilePic.FileName}";
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ProfilePic.CopyTo(fileStream);
                }

                obj.ProfilePic = fileName;
            }
            else
            {
                obj.ProfilePic = null; // Or set a default image if needed
            }

            obj4.UpdateEmployee(obj);
            Log.Debug($"Employee updated successfully for ID: {EmployeeId}");

            Success(Message.UpdateMessage);
            return RedirectToPage("EmployeeList");
        }


        /// <summary>
        /// Handles GET request to delete an employee.
        /// </summary>
        /// <param name="EmployeeId">The employee ID to delete.</param>
        /// <returns>Redirects to employee list page after deletion.</returns>
        public IActionResult OnGetDelete(int EmployeeId)
        {
            Log.Debug($"UpdateEmployeeModel.OnGetDelete started for EmployeeId: {EmployeeId}");

            IDataService obj5 = new EmployeeManger();
            obj5.DeleteEmployee(EmployeeId);

            Log.Debug($"Employee deleted successfully for ID: {EmployeeId}");
            Success(Message.EmployeeDeletedSucessFully);

            return RedirectToPage("EmployeeList");
        }
    }
}
