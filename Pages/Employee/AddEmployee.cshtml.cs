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
    /// Razor Page Model to handle adding a new employee.
    /// </summary>
    [BindProperties]
    public class AddEmployeeModel : BaseModel
    {
        /// <summary>
        /// Name of the employee.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller than 20")]
        public string Name { get; set; }

        /// <summary>
        /// Email address of the employee.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Email")]
        [EmailAddress(ErrorMessage = " Enter Valid Email")]
        public string Email { get; set; }

        /// <summary>
        /// List of available departments.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Course")]
        public List<string> Item { get; set; }

        /// <summary>
        /// Selected department or status.
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Department name.
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// List of department or status options for dropdown.
        /// </summary>
        public List<string> StatusList { get; set; }

        /// <summary>
        /// Uploaded profile picture file.
        /// </summary>
        public IFormFile ProfilePic { get; set; }

        /// <summary>
        /// Login password for the employee.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Password")]
        public string Password { get; set; }

        /// <summary>
        /// Date of birth of the employee.
        /// </summary>
        [Required]
        public string DOB { get; set; }

        /// <summary>
        /// Phone number of the employee.
        /// </summary>
        [Required]
        public string Phone { get; set; }

        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// Constructor to initialize environment.
        /// </summary>
        /// <param name="env">Web hosting environment.</param>
        public AddEmployeeModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Handles GET request to populate dropdown lists.
        /// </summary>
        public void OnGet()
        {
            StatusList = AppCode.SelectDepartement();
            Selected = Constant.Active;

            Log.Debug("GET: AddEmployee page loaded.");
        }

        /// <summary>
        /// Handles POST request to save the new employee.
        /// </summary>
        /// <returns>Redirects to EmployeeList page on success, or redisplays page on failure.</returns>
        public IActionResult OnPost()
        {
            EmployeeInfo obj2 = new EmployeeInfo();
            obj2.Name = Name;
            obj2.Email = Email;
            obj2.Department = Department;
            obj2.Password = Password;
            obj2.Phone = Phone;
            obj2.CreatedBy = "System";
            obj2.UpdatedBy = "System";
            obj2.CreatedOnUTC = DateTime.UtcNow;
            obj2.UpdatedOnUTC = DateTime.UtcNow;
            obj2.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            DateTime parsedDOB;
            if (!DateHelper.TryParseDate(DOB, out parsedDOB))
            {
                ModelState.AddModelError("DOB", "Please enter a valid date");
                Log.Debug("DOB parsing failed.");
                return Page();
            }
            obj2.DOB = parsedDOB;

            Log.Debug("Attempting to upload profile picture...");
            if (ProfilePic != null && ProfilePic.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "ProfilePics");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                    Log.Debug($"Created directory: {uploadsFolder}");
                }

                string fileName = $"{Guid.NewGuid()}_{ProfilePic.FileName}";
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ProfilePic.CopyTo(fileStream);
                }

                obj2.ProfilePic = fileName;
                Log.Debug($"Profile picture uploaded: {fileName}");
            }
            else
            {
                obj2.ProfilePic = null;
                Log.Debug("No profile picture uploaded.");
            }

            IDataService obj = new EmployeeManger();
            Log.Debug("Calling AddEmployee from EmployeeManager service.");
            OperationalResult operationResult = obj.AddEmployee(obj2);

            Log.Debug($"POST: AddEmployee attempted for '{obj2.Name}' by {obj2.CreatedBy}.");

            if (operationResult.Status == (int)OperationalResult.OperationStatus.success)
            {
                Log.Debug($"AddEmployee SUCCESS: {operationResult.Message}");
                Success(operationResult.Message);
            }
            else
            {
                Log.Debug($"AddEmployee FAILED: {operationResult.Message}");
                StatusList = AppCode.SelectDepartement();
                Selected = Constant.Active;
                Warning(operationResult.Message);
                return Page();
            }

            return RedirectToPage("EmployeeList");
        }
    }
}
