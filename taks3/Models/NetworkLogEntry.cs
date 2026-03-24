using System;

namespace Task3App.Models;

public class NetworkLogEntry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Method { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long DurationMs { get; set; }
    public string Body { get; set; } = string.Empty;
    
    public override string ToString() => $"[{Timestamp:HH:mm:ss.fff}] {Method} {Url} - {Status} ({DurationMs}ms)";
}
