using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Task3App.Models;

namespace Task3App.Services;

public class HttpServerService
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly ConcurrentBag<string> _messages = new();
    private readonly DateTime _startTime = DateTime.Now;

    public bool IsRunning => _listener?.IsListening ?? false;

    public void Start(int port)
    {
        if (port < 1024 || port > 65535)
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1024 and 65535.");

        if (IsRunning) return;

        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();

        _cts = new CancellationTokenSource();
        Task.Run(() => RunServerLoop(_cts.Token), _cts.Token);
    }

    public void Stop()
    {
        if (!IsRunning) return;
        
        _cts?.Cancel();
        _listener?.Stop();
        _listener?.Close();
        _listener = null;
    }

    private async Task RunServerLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested && _listener != null && _listener.IsListening)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                _ = Task.Run(() => ProcessRequestAsync(context), token);
            }
            catch (HttpListenerException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Server loop error");
            }
        }
    }

    private async Task ProcessRequestAsync(HttpListenerContext context)
    {
        var sw = Stopwatch.StartNew();
        var request = context.Request;
        var response = context.Response;
        var logEntry = new NetworkLogEntry
        {
            Method = request.HttpMethod ?? "UNKNOWN",
            Url = request.Url?.ToString() ?? "unknown",
            Timestamp = DateTime.Now
        };

        try
        {
            if (request.HttpMethod == "GET")
            {
                var dict = new
                {
                    uptime = (DateTime.Now - _startTime).ToString(@"dd\.hh\:mm\:ss"),
                    processedRequests = MetricsService.Instance.TotalRequests
                };
                
                string json = JsonSerializer.Serialize(dict);
                logEntry.Body = "(GET Request no body)";
                
                await SendJsonAsync(response, json, 200);
                logEntry.Status = "200 OK";
            }
            else if (request.HttpMethod == "POST")
            {
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding ?? System.Text.Encoding.UTF8);
                string requestBody = await reader.ReadToEndAsync();
                logEntry.Body = requestBody;
                
                try
                {
                    // Validate JSON
                    using var doc = JsonDocument.Parse(requestBody);
                    _messages.Add(requestBody);

                    var resObj = new { id = Guid.NewGuid().ToString() };
                    await SendJsonAsync(response, JsonSerializer.Serialize(resObj), 200);
                    logEntry.Status = "200 OK";
                }
                catch (JsonException)
                {
                    await SendJsonAsync(response, JsonSerializer.Serialize(new { error = "Invalid JSON" }), 400);
                    logEntry.Status = "400 Bad Request";
                }
            }
            else
            {
                await SendJsonAsync(response, JsonSerializer.Serialize(new { error = "Method not allowed" }), 405);
                logEntry.Status = "405 Method Not Allowed";
            }
        }
        catch (Exception ex)
        {
            logEntry.Status = "500 Internal Server Error";
            logEntry.Body += $" | Error: {ex.Message}";
            try { await SendJsonAsync(response, JsonSerializer.Serialize(new { error = "Internal server error" }), 500); } catch { }
        }
        finally
        {
            sw.Stop();
            logEntry.DurationMs = sw.ElapsedMilliseconds;
            MetricsService.Instance.AddLog(logEntry);
            response.Close();
        }
    }

    private static async Task SendJsonAsync(HttpListenerResponse response, string json, int statusCode)
    {
        response.StatusCode = statusCode;
        response.ContentType = "application/json";
        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(json);
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
    }
}
