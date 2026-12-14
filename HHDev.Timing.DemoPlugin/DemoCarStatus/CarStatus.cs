using HHDev.Core.NETStandard.Src;
using HHDev.Timing.Plugins.Wpf.Displays;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;

namespace HHDev.Timing.DemoPlugin.DemoCarStatus;

// One tab of the car status display. HH Timing keeps the car chosen in its Car popup (in the layout too) and hands it
// over through the context; the display keeps its own option, whether the drivers are shown, in its settings. The option
// is a check box in HH Timing's options panel and a toggle in the ribbon, and the two follow each other.
public sealed class CarStatus : IDisplay, INotifyPropertyChanged
{
    private const string ICONS = "pack://application:,,,/HHDev.Timing.DemoPlugin;component/Resources/Icons/svg/";

    private readonly IDisplayContext _context;
    private readonly DisplayRibbonToggle _driversToggle;
    private readonly DelegateCommand _showDriveTimes;
    private bool _showDrivers = true;

    public CarStatus(IDisplayContext context)
    {
        _context = context;
        _driversToggle = new DisplayRibbonToggle("Drivers", new Uri(ICONS + "drivers.svg"), _showDrivers);
        _showDriveTimes = new DelegateCommand(_ => _context.SelectedCar != null, ShowDriveTimes);
        View = new DemoCarStatusView { DataContext = this };
        OptionsView = new DemoCarStatusOptionsView { DataContext = this };
        RibbonGroups = [new DisplayRibbonGroup("Car Status", [new DisplayRibbonButton("Drive Times", new Uri(ICONS + "drive-times.svg"), _showDriveTimes), _driversToggle])];
        _driversToggle.PropertyChanged += DriversToggle_PropertyChanged;
        _context.PropertyChanged += Context_PropertyChanged;
        UpdateTitle();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public IDisplayContext Context => _context;

    public bool ShowDrivers
    {
        get => _showDrivers;
        set
        {
            if (_showDrivers == value)
            {
                return;
            }

            _showDrivers = value;
            _driversToggle.IsChecked = value;
            OnPropertyChanged();
        }
    }

    public FrameworkElement View { get; }

    public FrameworkElement OptionsView { get; }

    public IReadOnlyList<DisplayRibbonGroup> RibbonGroups { get; }

    public string SaveSettings() => JsonSerializer.Serialize(new CarStatusSettings(ShowDrivers));

    // Also when a template is applied to the open display: the option's check box and toggle follow ShowDrivers.
    public void LoadSettings(string settings) => ShowDrivers = JsonSerializer.Deserialize<CarStatusSettings>(settings)?.ShowDrivers ?? true;

    public void Dispose()
    {
        _context.PropertyChanged -= Context_PropertyChanged;
        _driversToggle.PropertyChanged -= DriversToggle_PropertyChanged;
    }

    private void Context_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IDisplayContext.SelectedCar))
        {
            UpdateTitle();
            _showDriveTimes.OnCanExecuteChanged();
        }
    }

    private void DriversToggle_PropertyChanged(object sender, PropertyChangedEventArgs e) => ShowDrivers = _driversToggle.IsChecked;

    // The popup follows the chosen car, as the display does.
    private void ShowDriveTimes() => _context.ShowPopup(new DriveTimesView { DataContext = _context }, "Drive Times");

    private void UpdateTitle() => _context.Title = _context.SelectedCar is { } car ? $"Status - {car.Id}" : "Status";

    private void OnPropertyChanged([CallerMemberName] string propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private sealed record CarStatusSettings(bool ShowDrivers);
}
