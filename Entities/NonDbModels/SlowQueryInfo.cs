public class SlowQueryInfo
{
    // Basic query information
    public string QueryText { get; set; }
    public int ExecutionCount { get; set; }

    // Timing metrics (in seconds)
    public double TotalSeconds { get; set; }
    public double LastExecutionSeconds { get; set; }
    public double MinSeconds { get; set; }
    public double MaxSeconds { get; set; }

    // Memory/IO metrics
    public long TotalLogicalReads { get; set; }
    public long LastLogicalReads { get; set; }
    public long MinLogicalReads { get; set; }
    public long MaxLogicalReads { get; set; }

    // Calculated properties
    public double AverageSeconds => ExecutionCount > 0 
        ? TotalSeconds / ExecutionCount 
        : 0;

    public double AverageLogicalReads => ExecutionCount > 0 
        ? TotalLogicalReads / ExecutionCount 
        : 0;

    // Analysis properties
    public QueryPerformanceLevel PerformanceLevel => AnalyzePerformance();

    private QueryPerformanceLevel AnalyzePerformance()
    {
        if (AverageSeconds > 5.0 || AverageLogicalReads > 10000)
            return QueryPerformanceLevel.Critical;
        if (AverageSeconds > 1.0 || AverageLogicalReads > 1000)
            return QueryPerformanceLevel.Warning;
        return QueryPerformanceLevel.Acceptable;
    }
}

public enum QueryPerformanceLevel
{
    Acceptable,
    Warning,
    Critical
}
