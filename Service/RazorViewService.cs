
using Entities.DatabaseModels;
using jsreport.Binary.Linux;
using jsreport.Local;
using jsreport.Types;
using Microsoft.Extensions.Configuration;
using Razor.Templating.Core;
using Service.Contracts;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;


namespace Service
{
    public class RazorViewService : IRazorViewService
    {
        private readonly IHostEnvironment _hostingEnvironment;

        public RazorViewService(IConfiguration configuration, IHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
           
            
        }

        private async Task<string> GenerateExcelFile(string html, string fileName)
        {
            var rs = new LocalReporting()
                .KillRunningJsReportProcesses()
                .UseBinary(RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? JsReportBinary.GetBinary()
                : jsreport.Binary.Linux.JsReportBinary.GetBinary())
                .Configure(cfg => cfg.DoTrustUserCode().FileSystemStore().BaseUrlAsWorkingDirectory())
                .AsUtility()
                .Create();
            var generatedFile = await rs.RenderAsync(new RenderRequest
            {
                Template = new Template
                {
                    Recipe = Recipe.HtmlToXlsx,
                    Engine = Engine.JsRender,
                    Content = html
                }
            });
            var file = File.Open($"{fileName}.xlsx", FileMode.Create);
            await generatedFile.Content.CopyToAsync(file);
            generatedFile.Content.Seek(0, SeekOrigin.Begin);
            file.Close();
            return $"{fileName}.xlsx";
        }

        public async Task<string> GenerateFile(ReportFileFormat reportFileFormat, string html, string fileName, string format = "A3", bool isLandscape = true, string margin = "10")
        {
            switch (reportFileFormat){
                case ReportFileFormat.PDF:
                    return await GeneratePDFFile(html, fileName, format, isLandscape, margin);
                case ReportFileFormat.Excel:
                    return await GenerateExcelFile(html, fileName);
                default:
                    return await GeneratePDFFile(html, fileName, format, isLandscape,margin);
            }
        }

        private async Task<string> GeneratePDFFile(string html, string fileName, string format = "A3", bool isLandscape = true, string margin = "10")
        {
            var rs = new LocalReporting()
                .KillRunningJsReportProcesses()
                .UseBinary(RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                ? JsReportBinary.GetBinary()
                : jsreport.Binary.Linux.JsReportBinary.GetBinary())
                .Configure(cfg => cfg.DoTrustUserCode().FileSystemStore().BaseUrlAsWorkingDirectory())
                .AsUtility()
                .Create();
            var generatedPdf = await rs.RenderAsync(new RenderRequest
            {
                Template = new Template
                {
                    Recipe = Recipe.ChromePdf,
                    Engine = Engine.None,
                    Content = html,
                    Chrome = new Chrome
                    {
                        MarginTop = margin,
                        MarginBottom = margin,
                        MarginLeft = margin,
                        MarginRight = margin,
                        Format = format,
                        Landscape = isLandscape
                    }
                }
            });
            var file = File.Open($"{fileName}.pdf", FileMode.Create);
            await generatedPdf.Content.CopyToAsync(file);
            generatedPdf.Content.Seek(0, SeekOrigin.Begin);
            file.Close();
            return $"{fileName}.pdf";
        }

        public async Task<string> GetHTMLFromView<T>(string fileName, T model)
        {
            var path = Path.Combine($"{fileName}");
            return await RazorTemplateEngine.RenderAsync(path, model);
            //return await RazorTemplateEngine.RenderAsync($"~/FoodEaseAPI/Service.Contracts/Views/SalesByItem.cshtml", model);
        }
    }
} 