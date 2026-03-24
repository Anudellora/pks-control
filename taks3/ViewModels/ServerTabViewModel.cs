using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using Task3App.Services;

namespace Task3App.ViewModels;

public partial class ServerTabViewModel : ViewModelBase
{
    private readonly HttpServerService _serverService = new();

    [ObservableProperty]
    private string _port = "8080";

    [ObservableProperty]
    private string _logs = string.Empty;

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private string _statusMessage = "Stopped";

    [RelayCommand]
    private void StartStop()
    {
        if (IsRunning)
        {
            _serverService.Stop();
            IsRunning = false;
            StatusMessage = "Stopped";
            Logs += $"[{DateTime.Now:HH:mm:ss}] Server stopped.\n";
        }
        else
        {
            if (int.TryParse(Port, out int port) && port >= 1024 && port <= 65535)
            {
                try
                {
                    _serverService.Start(port);
                    IsRunning = true;
                    StatusMessage = $"Running on port {port}";
                    Logs += $"[{DateTime.Now:HH:mm:ss}] Server started on port {port}.\n";
                }
                catch (Exception ex)
                {
                    Logs += $"[{DateTime.Now:HH:mm:ss}] Error: {ex.Message}\n";
                }
            }
            else
            {
                Logs += $"[{DateTime.Now:HH:mm:ss}] Invalid port. Must be 1024-65535.\n";
            }
        }
    }
}
