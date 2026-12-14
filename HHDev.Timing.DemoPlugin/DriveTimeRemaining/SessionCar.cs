using HHDev.Timing.Plugins.Displays;

namespace HHDev.Timing.DemoPlugin.DriveTimeRemaining;

// A row of the drive time remaining display: a car of one of its sessions.
public sealed record SessionCar(IDisplaySession Session, IDisplayCar Car);
