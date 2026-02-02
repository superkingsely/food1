using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Service.Contracts;
using LoggingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using static Entities.Utilities.FileUtil;
using System.Text.RegularExpressions;

namespace Service
{
    public class DbDiagnosticService : IDbDiagnosticService
    {
        // private readonly ILogger<DatabaseDiagnostics> _logger;
        // private readonly DatabaseDiagnostics _diagnostics;
        // private readonly DbContext _context;
        private readonly LogManager _logManager;

        public DbDiagnosticService(/*DatabaseDiagnostics diagnostics, ILogger<DatabaseDiagnostics> logger, DbContext context*/)
        {
            _logManager = new LogManager("Logs");
            // _diagnostics = diagnostics;
            // _logger = logger;
            // _context = context;

        }

            public string GetLogFilePath()
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var logPath = Path.Combine(baseDir, "Logs");
                
                // Create directory if it doesn't exist
                if (!Directory.Exists(logPath))
                    Directory.CreateDirectory(logPath);
                    
                return logPath;
            }
            
            public List<string> GetRecentLogFiles(int days = 7)
            {
                var logPath = GetLogFilePath();
                return Directory.GetFiles(logPath, "app-*.txt")
                    .Where(f => File.GetCreationTime(f) > DateTime.Now.AddDays(-days))
                    .OrderByDescending(f => File.GetCreationTime(f))
                    .ToList();
            }

            public async Task GetJsonLogs(string output)
            {
                //string pth = "full_logs.json";

                //Directory.CreateDirectory(Path.GetDirectoryName(output));

                var logs = await _logManager.ReadLogsAsync(DateTime.Now.AddDays(-7), DateTime.Now);

                switch (ExportFormat.Json)
                {
                    case ExportFormat.Json:
                    await  ExportToJsonAsync(logs, output);
                    break;
                    default:
                    throw new ArgumentException("Unsupported export format", nameof(ExportFormat.Json));
                }
                
                


                // return Directory.GetFiles(logPath, "app-*.txt")
                //     .Where(f => File.GetCreationTime(f) > DateTime.Now.AddDays(-days))
                //     .OrderByDescending(f => File.GetCreationTime(f))
                //     .ToList();
            }



            
            public async Task<List<string>> SearchLogs(string searchTerm, int days = 7)
            {
                var matches = new List<string>();
                var files = GetRecentLogFiles(days);
                
                foreach (var file in files)
                {
                    var lines = await File.ReadAllLinesAsync(file);
                    matches.AddRange(lines.Where(l => l.Contains(searchTerm)));
                }
                
                return matches;
            }

            private async Task ExportToJsonAsync(List<LogEntry> logs, string outputPath)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var jsonString = JsonSerializer.Serialize(logs, options);
                await File.WriteAllTextAsync(outputPath, jsonString);
            }
    

        

        // public async Task CheckConnections()
        // {
        //     int activeConnections = await _diagnostics.GetActiveConnectionCount();
           
        //     if (activeConnections > 100) 
        //     {
                
        //         _logger.LogWarning($"High number of active connections: {activeConnections}");
        //     }
        // }

        // // Method to Track long-running queries
    // public async Task<List<SlowQueryInfo>> GetSlowQueries()
    // {
    //     const string query = @"
    //         SELECT 
    //             qs.execution_count,
    //             qs.total_elapsed_time / 1000000.0 as seconds,
    //             qs.last_elapsed_time / 1000000.0 as last_seconds,
    //             qs.min_elapsed_time / 1000000.0 as min_seconds,
    //             qs.max_elapsed_time / 1000000.0 as max_seconds,
    //             qs.total_logical_reads,
    //             qs.last_logical_reads,
    //             qs.min_logical_reads,
    //             qs.max_logical_reads,
    //             q.text
    //         FROM sys.dm_exec_query_stats qs
    //         CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) q
    //         WHERE qs.total_elapsed_time > 1000000  -- queries taking more than 1 second
    //         ORDER BY qs.total_elapsed_time DESC";

    //     return await _context.Database
    //         .ExecuteSqlRawAsync(query);
    // }

    }
    
}
