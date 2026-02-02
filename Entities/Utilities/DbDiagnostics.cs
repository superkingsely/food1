using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class DatabaseDiagnostics
{
    private readonly ILogger<DatabaseDiagnostics> _logger;
    private readonly DbContext _context;

    public DatabaseDiagnostics(ILogger<DatabaseDiagnostics> logger, DbContext context)
    {
        _logger = logger;
        _context = context;
    }

    // Monitor active connections
    public async Task<int> GetActiveConnectionCount()
    {
        const string query = @"
            SELECT COUNT(*) 
            FROM sys.dm_exec_connections";
        
        return await _context.Database
            .ExecuteSqlRawAsync(query);
    }
}

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; }
    public string Message { get; set; }
    public string Exception { get; set; }
    public Dictionary<string, string> AdditionalData { get; set; }
    public LogEntry()
    {
        AdditionalData = new Dictionary<string, string>();
    }
}

public class ComprehensiveLogEntry
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; }
    public string FullMessage { get; set; }
    public Dictionary<string, object> ParsedDetails { get; set; } = new Dictionary<string, object>();
}



