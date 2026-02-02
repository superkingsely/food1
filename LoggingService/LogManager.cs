using System.Globalization;
using System.Text.RegularExpressions;

public class LogManager
{
    private readonly string _logPath;
    private const string LOG_FILE_PATTERN = "app-*.txt";
    private static readonly Regex LogParser = new(
        @"^(?<timestamp>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}.\d{3} [\+\-]\d{2}:\d{2}) \[(?<level>[A-Z]{3,})\] (?<message>.*?)(?:(?:\r\n|\n)(?<exception>.*?))?(?=(?:\r\n|\n)\d{4}-\d{2}-\d{2}|\Z)",
        RegexOptions.Compiled | RegexOptions.Singleline);

    public LogManager(string logPath)
    {
        _logPath = logPath ;
        EnsureDirectoryExists();
    }

    private void EnsureDirectoryExists()
    {
        if (!Directory.Exists(_logPath))
        {
            Directory.CreateDirectory(_logPath);
        }
    }

    public async Task<List<LogEntry>> ReadLogsAsync(DateTime startDate, DateTime endDate, string? level = null)
    {
        var logs = new List<LogEntry>();
        var relevantFiles = GetLogFilesBetweenDates(startDate, endDate);

        foreach (var file in relevantFiles)
        {
            var fileContent = await File.ReadAllTextAsync(file);
            var matches = LogParser.Matches(fileContent);

            var entries = matches
                .Select(c => ParseLogEntry(c))
                .Where(c => c != null &&
                               c.Timestamp >= startDate &&
                               c.Timestamp <= endDate &&
                               (level == null || c.Level.Equals(level, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            logs.AddRange(entries);
        }

        return logs.OrderByDescending(l => l.Timestamp).ToList();
    }

    private List<string> GetLogFilesBetweenDates(DateTime startDate, DateTime endDate)
    {
        return Directory.EnumerateFiles(_logPath, LOG_FILE_PATTERN)
            .Where(f => {
                var fileInfo = new FileInfo(f);
                var fileDate = fileInfo.CreationTime.Date;
                return fileDate >= startDate.Date && fileDate <= endDate.Date;
            })
            .OrderByDescending(f => f)
            .ToList();
    }

    private LogEntry ParseLogEntry(Match match)
    {
        try
        {
            return new LogEntry
            {
                Timestamp = DateTime.ParseExact(
                    match.Groups["timestamp"].Value,
                    "yyyy-MM-dd HH:mm:ss.fff zzz",
                    CultureInfo.InvariantCulture),
                Level = match.Groups["level"].Value,
                Message = match.Groups["message"].Value.Trim(),
                Exception = match.Groups["exception"].Success 
                    ? match.Groups["exception"].Value.Trim() 
                    : null
            };
        }
        catch
        {
            return null;
        }
    }

    public async Task<IEnumerable<LogEntry>> SearchLogsAsync(
        DateTime startDate, 
        DateTime endDate, 
        string searchTerm,
        string level = null,
        bool includeExceptions = true)
    {
        var logs = await ReadLogsAsync(startDate, endDate, level);
        
        return logs.Where(log => 
            log.Message.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            (includeExceptions && 
             log.Exception != null && 
             log.Exception.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
    }

//     public async Task<Dictionary<string, int>> GetLogLevelDistributionAsync(
//         DateTime startDate, 
//         DateTime endDate)
//     {
//         var logs = await ReadLogsAsync(startDate, endDate);
//         return logs.GroupBy(l => l.Level)
//                   .ToDictionary(g => g.Key, g => g.Count());
//     }

//     public async Task<List<LogEntry>> GetErrorsAndWarningsAsync(
//         DateTime startDate, 
//         DateTime endDate)
//     {
//         var logs = await ReadLogsAsync(startDate, endDate);
//         return logs.Where(l => 
//             l.Level.Equals("ERROR", StringComparison.OrdinalIgnoreCase) ||
//             l.Level.Equals("WARNING", StringComparison.OrdinalIgnoreCase))
//             .OrderByDescending(l => l.Timestamp)
//             .ToList();
//     }
}