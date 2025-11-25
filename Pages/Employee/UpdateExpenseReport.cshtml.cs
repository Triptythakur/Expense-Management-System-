using Expense_Management.CommanFunction;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CoreLayer.BussinessObject;
using CoreLayer.Service;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for updating and deleting expense reports.
    /// </summary>
    [BindProperties(SupportsGet = true)]
    public class UpdateExpenseReportModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the department name.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Department Name")]
        [StringLength(20, ErrorMessage = "Name must be smaller tha 20")]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the report description.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the title of the report.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the list of available departments.
        /// </summary>
        public List<string> DepartmentList { get; set; }

        /// <summary>
        /// Gets or sets the selected status.
        /// </summary>
        [Required(ErrorMessage = "Please enter")]
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets the ID of the report being updated.
        /// </summary>
        
        public int ReportId { get; set; }

        /// <summary>
        /// Gets or sets the expense items of the report.
        /// </summary>
        [Required(ErrorMessage = "Please enter the ExpenseItem")]
        public string ExpenseItems { get; set; }

        /// <summary>
        /// Handles GET requests to load the existing report for editing.
        /// </summary>
        public void OnGet()
        {
            Log.Debug($"UpdateExpenseReportModel.OnGet called with ReportId: {ReportId}");

            DepartmentList = AppCode.SelectDepartement();
            Selected = Constant.Active;
            IDataService obj3 = new EmployeeManger();
            ExpenseReport s = obj3.GetByReportId(ReportId);

            Department = s.Department;
            Title = s.Title;
            Description = s.Description;
            ExpenseItems = s.ExpenseItems;

            Log.Debug($"Loaded report details for ReportId: {ReportId}");
        }

        /// <summary>
        /// Handles POST requests to update the report.
        /// </summary>
        /// <returns>Redirects to the expense report list page.</returns>
        public IActionResult OnPost()
        {
            Log.Debug($"UpdateExpenseReportModel.OnPost called for ReportId: {ReportId}");

            IDataService obj4 = new EmployeeManger();
            ExpenseReport obj = obj4.GetByReportId(ReportId);

            if (obj == null)
            {
                Log.Debug($"Report not found for ReportId: {ReportId}. Redirecting to list.");
                return Redirect("ExpenseReportList");
            }

            obj.Department = Department;
            obj.Title = Title;
            obj.Description = Description;
            obj.ExpenseItems = ExpenseItems;
            obj.UpdatedBy = "System";
            obj.UpdatedOnUTC = DateTime.UtcNow;
            obj.IpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            obj4.UpdateReport(obj);

            Log.Debug($"Report updated successfully for ReportId: {ReportId}");
            Success(Message.UpdateMessage);

            return RedirectToPage("ExpenseReportList");
        }

        /// <summary>
        /// Handles GET requests to delete a report by ID.
        /// </summary>
        /// <param name="ReportId">ID of the report to delete.</param>
        /// <returns>Redirects to the expense report list page.</returns>
        public IActionResult OnGetDelete(int ReportId)
        {
            Log.Debug($"UpdateExpenseReportModel.OnGetDelete called for ReportId: {ReportId}");

            IDataService obj5 = new EmployeeManger();
            obj5.DeleteReport(ReportId);

            Log.Debug($"Report deleted successfully for ReportId: {ReportId}");
            Success(Message.EmployeeDeletedSucessFully);

            return RedirectToPage("ExpenseReportList");
        }
    }
}

