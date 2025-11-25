using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for displaying a list of departments.
    /// </summary>
    public class DepartmentListModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the list of departments.
        /// </summary>
        public List<Department> DepartmentList { get; set; }

        /// <summary>
        /// Handles the GET request and retrieves the list of departments.
        /// </summary>
        public void OnGet()
        {
            LogMessage("Calling list OnGet method");

            IDataService obj = new EmployeeManger();
            DepartmentList = obj.GetAllDepartment();

            LogMessage("Executed list OnGet method");
        }

        /// <summary>
        /// Logs a normal debug message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        private void LogMessage(string message)
        {
            Log.Debug(message);
        }

        /// <summary>
        /// Logs an Add action message.
        /// </summary>
        /// <param name="entityName">The name of the entity being added.</param>
        private void LogAdd(string entityName)
        {
            LogMessage($"Add action performed on: {entityName}");
        }

        /// <summary>
        /// Logs an Update action message.
        /// </summary>
        /// <param name="entityName">The name of the entity being updated.</param>
        private void LogUpdate(string entityName)
        {
            LogMessage($"Update action performed on: {entityName}");
        }

        /// <summary>
        /// Logs a Delete action message.
        /// </summary>
        /// <param name="entityName">The name of the entity being deleted.</param>
        private void LogDelete(string entityName)
        {
            LogMessage($"Delete action performed on: {entityName}");
        }

        /// <summary>
        /// Logs a Send Mail action message.
        /// </summary>
        /// <param name="recipient">The recipient of the email.</param>
        private void LogSendMail(string recipient)
        {
            LogMessage($"Send mail action performed to: {recipient}");
        }
    }
}
