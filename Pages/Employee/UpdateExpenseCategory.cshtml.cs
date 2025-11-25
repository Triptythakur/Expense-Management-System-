using System.ComponentModel.DataAnnotations;
using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;
using System.IO;

namespace Expense_Management.Pages.Employee
{
    [BindProperties]
    public class UpdateExpenseCategoryModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the title of the expense category.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Title")]
        [StringLength(20, ErrorMessage = "Title must be smaller than 20")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description of the expense category.
        /// </summary>
        [Required(ErrorMessage = "Please enter the Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the uploaded bill file.
        /// </summary>
        public IFormFile? Bill { get; set; }  // Optional for update

        /// <summary>
        /// Gets or sets the ID of the expense category.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public int ExpenseCategoryId { get; set; }

        /// <summary>
        /// Handles the GET request for loading existing expense category data.
        /// </summary>
        public void OnGet()
        {
            Log.Debug("Entered OnGet method for UpdateExpenseCategory");
           

            IDataService obj3 = new EmployeeManger();
            Employees s = obj3.GetById(ExpenseCategoryId);

            if (s != null)
            {
                Title = s.Title;
                Description = s.Description;
            }

            Log.Debug("Exiting OnGet method with populated data");
        }

        /// <summary>
        /// Handles the POST request to update an existing expense category.
        /// </summary>
        /// <returns>Redirects to the list page after update.</returns>
        public IActionResult OnPost()
        {
            Log.Debug("Entered OnPost method for updating expense category");

            IDataService obj4 = new EmployeeManger();
            Employees obj = obj4.GetById(ExpenseCategoryId);

            if (obj == null)
            {
                Log.Debug("Expense category not found. Redirecting to Add page.");
                return Redirect("AddExpenseCategory");
            }

            obj.Title = Title;
            obj.Description = Description;

            if (Bill != null)
            {
                string fileName = $"{Guid.NewGuid()}_{Bill.FileName}";
                string path = $"C:\\Users\\Jyoti\\OneDrive\\Desktop\\Documents\\Files\\{fileName}";

                using (Stream filestream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    Bill.CopyTo(filestream);
                }

                obj.Bill = fileName;
                Log.Debug($"File uploaded and saved as {fileName}");
            }
           

            obj4.Update(obj);
            Log.Debug("Expense category updated successfully.");
            Success(Message.UpdateMessage);

            return RedirectToPage("ExpenseCategoryList");
        }

        /// <summary>
        /// Handles the GET request to delete an expense category.
        /// </summary>
        /// <param name="ExpenseCategoryId">The ID of the category to delete.</param>
        /// <returns>Redirects to the list page after deletion.</returns>
        public IActionResult OnGetDelete(int ExpenseCategoryId)
        {
            Log.Debug($"Entered OnGetDelete method for ID {ExpenseCategoryId}");

            IDataService obj5 = new EmployeeManger();
            obj5.Delete(ExpenseCategoryId);
            Success(Message.UpdateMessage);

            Log.Debug("Expense category deleted successfully.");
           

            return RedirectToPage("ExpenseCategoryList");
        }
    }
}


