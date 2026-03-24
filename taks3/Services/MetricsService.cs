using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Threading;
using Avalonia.Threading;
using Task3App.Models;
using Serilog;

namespace Task3App.Services;

public class MetricsService
{
    public static MetricsService Instance { get; } = new();

    public ObservableCollection<NetworkLogEntry> Logs { get; } = new();
    
    private int _totalGetRequests;
    private int _totalPostRequests;
    private long _totalProcessingTimeMs;
    private int _totalRequests;
    
    private readonly ConcurrentQueue<DateTime> _requestTimestamps = new();
    
    public int TotalGetRequests => _totalGetRequests;
    public int TotalPostRequests => _totalPostRequests;
    public int TotalRequests => _totalRequests;
    public double AverageProcessingTimeMs => _totalRequests == 0 ? 0 : (double)_totalProcessingTimeMs / _totalRequests;
    
    public void AddLog(NetworkLogEntry entry)
    {
        Interlocked.Increment(ref _totalRequests);
        Interlocked.Add(ref _totalProcessingTimeMs, entry.DurationMs);
        
        if (entry.Method.Equals("GET", StringComparison.OrdinalIgnoreCase))
            Interlocked.Increment(ref _totalGetRequests);
        else if (entry.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
            Interlocked.Increment(ref _totalPostRequests);
            
        _requestTimestamps.Enqueue(entry.Timestamp);
        
        CleanOldTimestamps();

        Dispatcher.UIThread.Post(() =>
        {
            Logs.Insert(0, entry);
            if (Logs.Count > 1000) Logs.RemoveAt(Logs.Count - 1);
        });
        
        Log.Information("Request: {Method} {Url} | Status: {Status} | Duration: {DurationMs}ms | Body: {Body}", 
            entry.Method, entry.Url, entry.Status, entry.DurationMs, entry.Body);
    }
    
    public int GetRequestsPerMinute()
    {
        CleanOldTimestamps();
        return _requestTimestamps.Count;
    }

    private void CleanOldTimestamps()
    {
        while (_requestTimestamps.TryPeek(out DateTime oldest) && (DateTime.Now - oldest).TotalMinutes > 1)
        {
            _requestTimestamps.TryDequeue(out _);
        }
    }
}
