using CoreLayer.BussinessObject;
using CoreLayer.Service;
using Expense_Management.CommanFunction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjectServiceLayer.Service;
using NLog;
using Expense_Management.Pages;
using System.IO;
using System.ComponentModel.DataAnnotations;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Page model for adding an expense category.
    /// </summary>
    [BindProperties]
    public class AddExpenseCategoryModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the title of the expense category.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Title")]
        [StringLength(20, ErrorMessage = "Title must be smaller tha 20")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description of the expense category.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the bill file uploaded.
        /// </summary>
        [Required(ErrorMessage = "Please Enter The Bill")]
        public IFormFile Bill { get; set; }

        /// <summary>
        /// Gets or sets the list to determine if bill is mandatory.
        /// </summary>
        public List<string> IsBillMandatoryList { get; set; }

        /// <summary>
        /// On GET request, load mandatory bill options and write debug log.
        /// </summary>
        private readonly IWebHostEnvironment _env;
        public AddExpenseCategoryModel(IWebHostEnvironment env)
        {
            _env = env;
        }
        public void OnGet()
        {
          
        }

        /// <summary>
        /// On POST request, save the new expense category.
        /// </summary>
        public IActionResult OnPost()
        {
            Log.Debug("OnPost called - Saving new expense category.");
            
            Employees obj2 = new Employees();
            obj2.Title = Title;
            obj2.Description = Description;

            

            if (Bill != null && Bill.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "ProfilePics");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder); // Ensure directory exists
                }

                string fileName = $"{Guid.NewGuid()}_{Bill.FileName}";
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Bill.CopyTo(fileStream);
                }

                obj2.Bill = fileName;
            }
            else
            {
                obj2.Bill = null; // Or set a default image if needed
            }

            IDataService obj = new EmployeeManger();
            obj.Add(obj2);


            return RedirectToPage("ExpenseCategoryList");


        }
    }
}
