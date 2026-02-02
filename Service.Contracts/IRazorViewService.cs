using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IRazorViewService
    {
        Task<string> GetHTMLFromView<T>(string path, T model);
        Task<string> GenerateFile(ReportFileFormat reportFileFormat, string html, string fileName, string format = "A3", bool isLandscape = true, string margin = "10");
    }
}
