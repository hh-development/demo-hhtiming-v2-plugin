using HHDev.Timing.Plugins.Calculators;
using HHDev.Timing.Plugins.DataCache;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HHDev.Timing.DemoPlugin.DriveTime;

// DriveTimeRemaining counts down during a stint and holds the unused allowance at pit-in until the next stint.
// Car.Custom.DriveTime: a record of how long the car and each of its drivers have driven, and how long each driver may
// still drive of a maximum per driver, another fixed demo value. Views bind its Drivers list.
public sealed class DriveTimeCalculator : ISessionCalculatorDefinition
{
    public const string PROPERTY_NAME = "DriveTimeRemaining";
    public const string RECORD_NAME = "DriveTime";

    private const double MAXIMUM_STINT_SECONDS = 65 * 60;
    private const double MAXIMUM_DRIVER_SECONDS = 2 * 60 * 60;

    private CustomPropertyRef<TimeSpan> _driveTimeRemaining;
    private CustomPropertyRef<CarDriveTime> _driveTime;

    public sealed record CarDriveTime(TimeSpan Driven, IReadOnlyList<DriverDriveTime> Drivers);

    public sealed record DriverDriveTime(IDataCacheDriver Driver, TimeSpan Driven, TimeSpan Remaining);

    public void DeclareProperties(ICustomPropertyBuilder builder)
    {
        _driveTimeRemaining = builder.Declare<TimeSpan>(eEntityKind.Car,
                                                        PROPERTY_NAME,
                                                        new CustomPropertyOptions
                                                        {
                                                            DisplayName = "Drive Time Remaining",
                                                            Description = "Time left from the demo's 65-minute allowance, measured at pit-in for a finished stint.",
                                                        });
        _driveTime = builder.Declare<CarDriveTime>(eEntityKind.Car,
                                                   RECORD_NAME,
                                                   new CustomPropertyOptions
                                                   {
                                                       DisplayName = "Drive Time",
                                                       Description = "How long the car and each of its drivers have driven, and how long each driver may still drive (demo plugin: a 2 hour maximum per driver).",
                                                   });
    }

    public ISessionCalculator CreateCalculator(ISessionCalculatorContext context) => new Calculator(context, _driveTimeRemaining, _driveTime);

    private sealed class Calculator(ISessionCalculatorContext context, CustomPropertyRef<TimeSpan> driveTimeRemaining, CustomPropertyRef<CarDriveTime> driveTime)
        : ISessionCalculator
    {
        // A load or a fast-forward is not passed to the calculator as it is read (eCalculatorLoadMode.AfterLoad, the default):
        // it ends with one call with Loaded or BulkEnded, which works out every car.
        public void Handle(IReadOnlyList<SessionEvent> events)
        {
            foreach (var car in CarsToUpdate(events))
            {
                UpdateRemaining(car);
                UpdateDriveTime(car);
            }
        }

        // every car on each tick, so the values count down; between ticks, the cars that completed a lap or changed stint
        private IEnumerable<IDataCacheCar> CarsToUpdate(IReadOnlyList<SessionEvent> events)
        {
            if (events.Any(x => x is Tick or Loaded or BulkEnded or Reset))
            {
                return context.Session.Cars;
            }

            return events.Select(x => x switch
                         {
                             Added { Entity: IDataCacheLap { IsCompleted: true } lap } => lap.Car,
                             Changed { Entity: IDataCacheLap lap } change when change.Has(LapProperties.IsCompleted) => lap.Car,
                             Added { Entity: IDataCacheStint stint } => stint.Car,
                             Changed { Entity: IDataCacheStint stint } => stint.Car,
                             _ => null,
                         })
                         .Where(x => x != null)
                         .Distinct();
        }

        private void UpdateRemaining(IDataCacheCar car)
        {
            var stint = car.Stints.Count > 0 ? car.Stints[^1] : null;
            var end = stint?.Finished == true ? stint.EndTime?.SessionTime : context.Session.SessionTime;
            var stintSeconds = end - stint?.StartTime?.SessionTime;
            if (stintSeconds == null)
            {
                context.Clear(car, driveTimeRemaining);
                return;
            }

            context.Set(car, driveTimeRemaining, Seconds(MAXIMUM_STINT_SECONDS - stintSeconds.Value));
        }

        // An equal record is not sent again, so whole seconds keep it from changing on every tick.
        private void UpdateDriveTime(IDataCacheCar car)
        {
            var drivers = car.Drivers.Select(x => new DriverDriveTime(x, Seconds(Driven(x)), Seconds(MAXIMUM_DRIVER_SECONDS - Driven(x)))).ToArray();
            context.Set(car, driveTime, new CarDriveTime(Seconds(car.Drivers.Sum(Driven)), drivers));
        }

        // null until the driver has been in the car
        private static double Driven(IDataCacheDriver driver) => driver.DrivingTime ?? 0;

        private static TimeSpan Seconds(double seconds) => TimeSpan.FromSeconds(Math.Max(0, Math.Round(seconds)));
    }
}
