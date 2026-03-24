using System;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.Defaults;
using Task3App.Models;
using Task3App.Services;

namespace Task3App.ViewModels;

public partial class MonitoringTabViewModel : ViewModelBase
{
    private readonly DispatcherTimer _timer;

    public ObservableCollection<NetworkLogEntry> Logs => MetricsService.Instance.Logs;

    [ObservableProperty]
    private int _totalGet;

    [ObservableProperty]
    private int _totalPost;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private double _averageTimeMs;

    public ObservableCollection<ObservableValue> PeakLoadValues { get; set; } = new();

    public ISeries[] Series { get; set; }

    public Axis[] XAxes { get; set; } = { new Axis { Name = "Time (moving window)" } };
    public Axis[] YAxes { get; set; } = { new Axis { Name = "Req / Min" } };

    public MonitoringTabViewModel()
    {
        for (int i = 0; i < 60; i++) PeakLoadValues.Add(new ObservableValue(0));

        Series = new ISeries[]
        {
            new LineSeries<ObservableValue>
            {
                Values = PeakLoadValues,
                Fill = null,
                GeometrySize = 0,
                LineSmoothness = 0.5
            }
        };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (s, e) => UpdateMetrics();
        _timer.Start();
    }

    private void UpdateMetrics()
    {
        TotalGet = MetricsService.Instance.TotalGetRequests;
        TotalPost = MetricsService.Instance.TotalPostRequests;
        TotalCount = MetricsService.Instance.TotalRequests;
        AverageTimeMs = Math.Round(MetricsService.Instance.AverageProcessingTimeMs, 2);

        int reqPerMin = MetricsService.Instance.GetRequestsPerMinute();
        
        PeakLoadValues.RemoveAt(0);
        PeakLoadValues.Add(new ObservableValue(reqPerMin));
    }
}
