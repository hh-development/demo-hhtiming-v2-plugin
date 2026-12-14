using HHDev.Timing.Plugins.Wpf.Displays;
using System;

namespace HHDev.Timing.DemoPlugin.DemoCarStatus;

// A display of plain WPF: it needs no DevExpress, so neither does the plugin.
public sealed class DemoCarStatusDisplay : IDisplayDefinition
{
    // saved in layouts: keep it when the name changes
    public string Id => "car-status";

    public string Name => "Demo Car Status";

    public Uri Icon { get; } = new("pack://application:,,,/HHDev.Timing.DemoPlugin;component/Resources/Icons/svg/car-status-display.svg");

    // HH Timing adds a Car popup to the display's ribbon and hands the chosen car over as IDisplayContext.SelectedCar, and
    // adds a Templates group: a template keeps the car and the settings, and is applied to an open display, which
    // CarStatus.LoadSettings allows
    public DisplayFeatures Features => DisplayFeatures.CarSelection | DisplayFeatures.Templates;

    public IDisplay CreateDisplay(IDisplayContext context) => new CarStatus(context);
}
