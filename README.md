# HH Timing V2 demo plugin

The demo uses one plugin class in one DLL. It registers two session calculators and two plain WPF displays through the HH Timing plugin interfaces.

- **Displays**: the car status display, on the *HHTiming Demo Plugin* ribbon page. It follows the car chosen in the
  **Car** popup HH Timing adds to its ribbon, and the layout keeps that car. It has an option in HH Timing's options
  panel, a **Drivers** toggle and a **Drive Times** button in its ribbon, and the button opens a popup. Beside it, the
  drive time remaining display lists every car's drive time remaining in the sessions and for the cars chosen in HH
  Timing's filter panel.
- **A session calculator** shows the unused portion of a 65-minute stint allowance in `Car.Custom.DriveTimeRemaining`.
  It counts down while the car is on track and holds the value at pit-in until the next stint starts. A loaded session
  shows the last stint's remaining allowance. A blank means the car has no stint. Zero means it used the full allowance.
  It is a `CountingDuration` with a stop time, so the calculator sets it only when a stint changes and HH Timing counts
  it. A column shows `Car.Custom.DriveTimeRemaining`, moving in whole seconds while it counts. A view reads
  `Car.Custom.DriveTimeRemaining.Current`, in seconds.
- **A reference**: `Car.Custom.FourthBestLap` points at each car's fourth fastest lap, so scoreboard columns and
  views read the lap itself, such as `Car.Custom.FourthBestLap.Time`.
- **A record**: `Car.Custom.DriveTime`, how long the car and each of its drivers have driven, and how long each driver
  may still drive (a 2 hour maximum per driver, a demo value). Its times are counting values too, taken from each
  driver's `DrivingTime`. The car status display binds its list of drivers.

## Build

1. Install HH Timing V2, or set `HHTIMING_DIRECTORY` to the folder of another HH Timing V2 build that has a
   `PluginHost.props` next to its executable.
2. Set the SDK version in `HHDev.Timing.DemoPlugin/HHDev.Timing.DemoPlugin.csproj` to the SDK of your HH Timing V2
   release, from nuget.org: its version starts with the version on HH Timing's About tab, such as
   `26.99.7.123-preview` for HH Timing V2 26.99.7.
3. `dotnet build`. A Debug build is copied to HH Timing's plugin folder; starting the project (F5 or `dotnet run`)
   starts HH Timing with `--plugin <build output>`.

## The calculators

`DriveTime/DriveTimeCalculator.cs` and `Laps/FourthBestLapCalculator.cs` declare the properties and work them out.
`HHTimingPlugin` lists them in `GetCalculators` of `ISessionCalculatorPlugin`, next to its displays. HH Timing runs,
times and turns off each one on its own: it creates each calculator once for each session and hands it what changed
after each batch of timing data, and the calculator writes only the properties it declared. A calculator lives as
long as its session, so it can keep what it works out between calls in its own fields.

## The car status display

`DemoCarStatus/DemoCarStatusDisplay.cs` describes the display, and `HHTimingPlugin` lists it in `GetDisplays` of
`IDisplayPlugin`. The display asks for `DisplayFeatures.CarSelection`, so HH Timing adds a **Car** popup to its ribbon,
hands the chosen car over through `IDisplayContext` as `SelectedCar` and keeps the choice in the layout.

`DemoCarStatus/CarStatus.cs` is the display itself (`IDisplay`) and the view's data context. The view binds to the
car's values through `Context.SelectedCar`, its `Custom` values among them, and `CarStatus` titles the display after
the car. It also shows the three ways a display adds controls of its own, all plain WPF and contract models:

- **Options**: `OptionsView` is `DemoCarStatusOptionsView`, a **Show drivers** check box. HH Timing adds an **Options**
  button to the ribbon, shows the view in its options panel and keeps in the layout whether the panel is open. The
  option itself is the display's: `SaveSettings` and `LoadSettings` keep it as JSON.
- **Ribbon buttons and toggles**: `RibbonGroups` has a *Car Status* group with a **Drive Times** button
  (`DisplayRibbonButton`) and a **Drivers** toggle (`DisplayRibbonToggle`). The button uses the SDK’s
  `HHDev.Core.NETStandard.Src.DelegateCommand`. When the selected car changes, `OnCanExecuteChanged()` tells
  the button to check whether a car is selected. The toggle and the check box follow each other through `ShowDrivers`.
- **A popup**: the Drive Times button calls `IDisplayContext.ShowPopup` with `DriveTimesView`, which lists how long each
  driver of the chosen car has driven and may still drive. HH Timing shows it in its own window, which closes with the
  display.

It asks for `DisplayFeatures.Templates` too, so HH Timing adds a **Templates** group with **Template Management**: a
template keeps the chosen car and the display's settings (**Show drivers**), and a new display opens with the template
marked as the default. Applying a template to an open display calls `LoadSettings` on it, which sets `ShowDrivers`, so
the check box, the toggle and the drivers list follow at once. Its templates are its own, not the drive time remaining
display's.

## The drive time remaining display

`DriveTimeRemaining/DriveTimeRemainingDisplay.cs` asks for `DisplayFeatures.Filtering` and offers the Category, Team and
Car dimensions (`FilterDimensions`). HH Timing adds its filter panel, the **Filtering** group with saved filters and the
default saved filter, and keeps the filter in the layout. `DriveTimeRemainingView` lists the session's cars through a collection of rows. It rebuilds those rows when the filter or session list changes, keeping cars that match `IDisplayContext.Filter.Matches`.

It also asks for `DisplayFeatures.MultipleSessions`, so the top of the filter panel chooses its sessions by
Championship, Year, Event and Session, as for HH Timing's graphs, once a session is loaded in the background. The view
lists the cars of each of `IDisplayContext.Sessions`: as one list with a Session column while **Combine sessions** is
ticked (`CombineSessions`), and grouped by session with its `Name` as the heading when it is not. The layout keeps the
sessions chosen.

Its options view, `DriveTimeRemainingOptionsView`, has a **Show minutes** check box (`DriveTimeRemainingOptions`, kept
in the display's settings as JSON), and the list shows the remaining times in minutes while it is ticked. The display
asks for `DisplayFeatures.Templates`: a template keeps the filter and the option, but not the sessions chosen, as for HH
Timing's own displays. Applying a template to an open display sets its filter, which the view hears through
`Filter.Changed`, and calls `LoadSettings`, which sets the option the list and the check box are bound to.
