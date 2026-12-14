using HHDev.Timing.DemoPlugin.DemoCarStatus;
using HHDev.Timing.DemoPlugin.DriveTime;
using HHDev.Timing.DemoPlugin.DriveTimeRemaining;
using HHDev.Timing.DemoPlugin.Laps;
using HHDev.Timing.Plugins;
using HHDev.Timing.Plugins.Calculators;
using HHDev.Timing.Plugins.Wpf.Displays;
using System;
using System.Collections.Generic;

namespace HHDev.Timing.DemoPlugin;

public class HHTimingPlugin : IHHTimingPlugin, ISessionCalculatorPlugin, IDisplayPlugin
{
    public Guid PluginId => Guid.Parse("{94C5AC56-CA12-4519-A4CA-B29F658162D5}");

    public string Name => "HHTiming Demo Plugin";

    public string AutoUpdateKey => "HHT-Demo";

    // HH Timing runs, times and turns off each of these on its own
    public IReadOnlyList<ISessionCalculatorDefinition> GetCalculators() => [new DriveTimeCalculator(), new FourthBestLapCalculator()];

    // each display has a button on the plugin's ribbon page
    public IReadOnlyList<IDisplayDefinition> GetDisplays() => [new DemoCarStatusDisplay(), new DriveTimeRemainingDisplay()];
}
