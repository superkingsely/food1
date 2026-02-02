using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IDbDiagnosticService
    {
        //Task CheckConnections();
        string GetLogFilePath();
        List<string> GetRecentLogFiles(int days = 7);
        Task<List<string>> SearchLogs(string searchTerm, int days = 7);
        //Task<List<LogEntry>> GetLogFiles();
        Task GetJsonLogs(string output);
        
    }
}
