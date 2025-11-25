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
    /// Razor Page Model for adding a new Designation.
    /// </summary>
    [BindProperties]
    public class AddDesignationModel : PageModel
    {
        /// <summary>
        /// Department name selected for the designation.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Salary range for the designation.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Salery")]
        public string SalaryRange { get; set; }

        /// <summary>
        /// Title of the designation.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// List of available departments for selection.
        /// </summary>
        public List<string> DesignationList { get; set; }

        /// <summary>
        /// Status selected (e.g., Active/Inactive).
        /// </summary>
        public string Selected { get; set; }

        /// <summary>
        /// Handles GET request to load department list and set
    

            public void OnGet()
        {
            DesignationList = AppCode.SelectDepartement();
            Selected = Constant.Active;
        }
        public IActionResult OnPost()
        {
            Designation obj2 = new Designation();
            obj2.Department = Department;
            obj2.Title = Title;
            obj2.SalaryRange = SalaryRange;
            obj2.CreatedBy = "System";
            obj2.UpdatedBy = "System";
            obj2.CreatedOnUTC = DateTime.UtcNow;
            obj2.UpdatedOnUTC = DateTime.UtcNow;
            obj2.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            IDataService obj = new EmployeeManger();
            obj.AddDesignation(obj2);

            return RedirectToPage("DesignationList");
        }
    }
}
