using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Task3App.Models;

namespace Task3App.Services;

public class HttpClientService
{
    private readonly HttpClient _client = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<string> SendRequestAsync(string method, string url, string? jsonBody)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            throw new ArgumentException("Invalid URL format.");

        var logEntry = new NetworkLogEntry
        {
            Method = method.ToUpper(),
            Url = url,
            Timestamp = DateTime.Now
        };
        
        var sw = Stopwatch.StartNew();
        
        try
        {
            HttpResponseMessage response;
            if (logEntry.Method == "POST")
            {
                if (!string.IsNullOrWhiteSpace(jsonBody))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(jsonBody);
                    }
                    catch (JsonException)
                    {
                        throw new ArgumentException("Invalid JSON format in Request Body.");
                    }
                }
                else
                {
                    jsonBody = "{}";
                }
                
                logEntry.Body = jsonBody;
                
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                response = await _client.PostAsync(uri, content);
            }
            else
            {
                logEntry.Body = "(GET Request)";
                response = await _client.GetAsync(uri);
            }
            
            var responseBody = await response.Content.ReadAsStringAsync();
            logEntry.Status = $"{(int)response.StatusCode} {response.ReasonPhrase}";
            return responseBody;
        }
        catch (HttpRequestException e)
        {
            logEntry.Status = "Network Error";
            throw new Exception($"Network error: {e.Message}");
        }
        catch (TaskCanceledException)
        {
            logEntry.Status = "Timeout";
            throw new Exception("Request timed out.");
        }
        catch (Exception e) when (e is not ArgumentException)
        {
            logEntry.Status = "Error";
            throw new Exception($"Unexpected error: {e.Message}");
        }
        finally
        {
            sw.Stop();
            logEntry.DurationMs = sw.ElapsedMilliseconds;
            MetricsService.Instance.AddLog(logEntry);
        }
    }
}
