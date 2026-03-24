using CommunityToolkit.Mvvm.ComponentModel;

namespace Task3App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ServerTabViewModel ServerTab { get; } = new();
    public ClientTabViewModel ClientTab { get; } = new();
    public MonitoringTabViewModel MonitoringTab { get; } = new();
}
