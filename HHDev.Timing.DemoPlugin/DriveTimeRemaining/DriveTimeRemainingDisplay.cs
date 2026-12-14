using HHDev.Timing.Plugins.Wpf.Displays;
using System;
using System.Collections.Generic;
using System.Windows;

namespace HHDev.Timing.DemoPlugin.DriveTimeRemaining;

// Every car's Car.Custom.DriveTimeRemaining, for the sessions and cars chosen in HH Timing's filter panel.
public sealed class DriveTimeRemainingDisplay : IDisplayDefinition
{
    // saved in layouts: keep it when the name changes
    public string Id => "drive-time-remaining";

    public string Name => "Drive Time Remaining";

    public Uri Icon { get; } = new("pack://application:,,,/HHDev.Timing.DemoPlugin;component/Resources/Icons/svg/drive-time-remaining-display.svg");

    // HH Timing adds its filter panel, with the sessions at its top, and its Filtering group, and hands the choices over as
    // IDisplayContext.Filter, Sessions and CombineSessions. It adds a Templates group too: a template keeps the filter and
    // the display's settings, and is applied to an open display, which Display.LoadSettings allows.
    public DisplayFeatures Features => DisplayFeatures.Filtering | DisplayFeatures.MultipleSessions | DisplayFeatures.Templates;

    public IReadOnlyList<string> FilterDimensions => [DisplayFilterDimensions.Category, DisplayFilterDimensions.Team, DisplayFilterDimensions.Car];

    public IDisplay CreateDisplay(IDisplayContext context)
    {
        var options = new DriveTimeRemainingOptions();
        return new Display(new DriveTimeRemainingView(context, options), options);
    }

    private sealed class Display(DriveTimeRemainingView view, DriveTimeRemainingOptions options) : IDisplay
    {
        public FrameworkElement View => view;

        public FrameworkElement OptionsView { get; } = new DriveTimeRemainingOptionsView { DataContext = options };

        public string SaveSettings() => options.Save();

        // Also when a template is applied to the open display: the list and the check box follow the options.
        public void LoadSettings(string settings) => options.Load(settings);

        public void Dispose()
        {
            view.Detach();
        }
    }
}
