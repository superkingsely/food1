using Entities.Utilities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;


namespace Entities.DataTransferObjects
{
    public class BulkUploadStaffDto
    {
        [Required(ErrorMessage = "Please select a file.")]
        [DataType(DataType.Upload)]
        [MaxFileSize(5 * 1024 * 1024)]
        [AllowedExtensions(new string[] { ".xls", ".csv", ".xlsx" })]
        public IFormFile FormFile { get; set; }

        [Required]
        public string RestaurantId { get; set; }
    }
    public class BulkUploadItemDto
    {
        [Required(ErrorMessage = "Please select a file.")]
        [DataType(DataType.Upload)]
        [MaxFileSize(5 * 1024 * 1024)]
        [AllowedExtensions(new string[] { ".xls", ".csv", ".xlsx" })]
        public IFormFile FormFile { get; set; }

        [Required]
        public string RestaurantId { get; set; }
    }

    public class BulkUploadUOMDto
    {
        [Required(ErrorMessage = "Please select a file.")]
        [DataType(DataType.Upload)]
        [MaxFileSize(5 * 1024 * 1024)]
        [AllowedExtensions(new string[] { ".xls", ".csv", ".xlsx" })]
        public IFormFile FormFile { get; set; }

        [Required]
        public string RestaurantId { get; set; }
    }
}
