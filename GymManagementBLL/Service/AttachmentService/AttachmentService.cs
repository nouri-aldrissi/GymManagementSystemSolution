using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace GymManagementBLL.Service.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] AllowedExtensions = {".jpg",".jpeg" ,".png"};
        private readonly long MaxFileSize = 5 * 1024 * 1024; // 5mb
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public AttachmentService(IWebHostEnvironment environment)
        {
            _WebHostEnvironment = environment;
        }

        public string? Upload(string folderName, IFormFile formFile)
        {
            try
            {
                if (string.IsNullOrEmpty(folderName) || formFile == null || formFile.Length == 0)
                    return null;

                if (formFile.Length > MaxFileSize)
                    return null;

                var extension = Path.GetExtension(formFile.FileName).ToLower();

                // ✅ السماح فقط بالامتدادات الموجودة في القائمة
                if (!AllowedExtensions.Contains(extension))
                    return null;

                var folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, "images", folderName);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + extension;

                var filePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);

                    formFile.CopyTo(stream);

                return fileName; // أو return Path.Combine("images", folderName, fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to upload file to folder '{folderName}': {ex}");
                return null;
            }
        }


        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                    return false;

                var filePath = Path.Combine(_WebHostEnvironment.WebRootPath, "images", folderName, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to delete file '{fileName}' from folder '{folderName}': {ex}");
                return false;
            }
        }

    }
}
