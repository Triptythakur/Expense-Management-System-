using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace Expense_Management.Pages.Employee
{
    /// <summary>
    /// Razor Page Model for retrieving and serving image files.
    /// </summary>
    public class ImageModel : BaseModel
    {
        /// <summary>
        /// Hosting environment used to access server paths.
        /// </summary>
        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageModel"/> class.
        /// </summary>
        /// <param name="env">Provides information about the web hosting environment.</param>
        public ImageModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Handles GET request to fetch and return an image file.
        /// </summary>
        /// <param name="fileName">The name of the image file to retrieve.</param>
        /// <returns>The image file as a FileResult or a NotFound result.</returns>
        public IActionResult OnGet(string fileName)
        {
            Log.Debug("ImageModel.OnGet started.");

            if (!string.IsNullOrEmpty(fileName))
            {
               
                string uploadFolder = Path.Combine(_env.WebRootPath, "Uploads", "ProfilePics");
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }
                string path = Path.Combine(uploadFolder, fileName);
                Log.Debug($"Attempting to read image file: {path}");

                var fileBytes = System.IO.File.ReadAllBytes(path);
                Log.Debug("Image file read successfully. Returning file content.");
                return File(fileBytes, "image/jpeg");
            }
            else
            {
                Log.Debug("No file name provided. Returning NotFound.");
                return NotFound();
            }
        }
    }
}


