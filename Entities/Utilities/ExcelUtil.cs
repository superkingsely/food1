using ExcelDataReader;
using ExcelMapper;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Entities.Utilities
{
    public static class ExcelUtil
    {
        public static List<T> ProcessFile<T>(IFormFile formFile) where T : class
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var stream = formFile.OpenReadStream();

            using var importer = new ExcelImporter(stream);

            ExcelSheet sheet = importer.ReadSheet();

            return sheet.ReadRows<T>().ToList();
        }
    }
}
