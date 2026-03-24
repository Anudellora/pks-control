using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Task3App.Services;

namespace Task3App.ViewModels;

public partial class ClientTabViewModel : ViewModelBase
{
    private readonly HttpClientService _clientService = new();

    [ObservableProperty]
    private string _url = "http://localhost:8080/";

    public ObservableCollection<string> Methods { get; } = new() { "GET", "POST" };

    [ObservableProperty]
    private string _selectedMethod = "GET";

    [ObservableProperty]
    private string _requestBody = "{\n  \"message\": \"Hello Server!\"\n}";

    [ObservableProperty]
    private string _responseBody = string.Empty;
    
    [ObservableProperty]
    private bool _isSending;

    [RelayCommand]
    private async Task SendAsync()
    {
        if (string.IsNullOrWhiteSpace(Url)) return;
        
        IsSending = true;
        ResponseBody = "Sending...";
        
        try
        {
            string resp = await _clientService.SendRequestAsync(SelectedMethod, Url, RequestBody);
            ResponseBody = resp;
        }
        catch (Exception ex)
        {
            ResponseBody = $"ERROR:\n{ex.Message}";
        }
        finally
        {
            IsSending = false;
        }
    }
}
