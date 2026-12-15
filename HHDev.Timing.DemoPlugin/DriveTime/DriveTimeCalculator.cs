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

    private CustomPropertyRef<CountingDuration> _driveTimeRemaining;
    private CustomPropertyRef<CarDriveTime> _driveTime;

    public sealed record CarDriveTime(CountingDuration Driven, IReadOnlyList<DriverDriveTime> Drivers);

    public sealed record DriverDriveTime(IDataCacheDriver Driver, CountingDuration Driven, CountingDuration Remaining);

    public void DeclareProperties(ICustomPropertyBuilder builder)
    {
        _driveTimeRemaining = builder.Declare<CountingDuration>(eEntityKind.Car,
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

    private sealed class Calculator(ISessionCalculatorContext context, CustomPropertyRef<CountingDuration> driveTimeRemaining, CustomPropertyRef<CarDriveTime> driveTime)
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

        // HH Timing counts the values between updates, so only a car whose stints or driving times changed is worked out again.
        private IEnumerable<IDataCacheCar> CarsToUpdate(IReadOnlyList<SessionEvent> events)
        {
            if (events.Any(x => x is Loaded or BulkEnded or Reset))
            {
                return context.Session.Cars;
            }

            return events.Select(x => x switch
                         {
                             Added { Entity: IDataCacheStint stint } => stint.Car,
                             Removed { Entity: IDataCacheStint stint } => stint.Car,
                             Changed { Entity: IDataCacheStint stint } change when change.Has(StintProperties.Finished)
                                 || change.Has(StintProperties.StartSessionTime) || change.Has(StintProperties.EndSessionTime) => stint.Car,
                             Added { Entity: IDataCacheDriver driver } => driver.Car,
                             Removed { Entity: IDataCacheDriver driver } => driver.Car,
                             Changed { Entity: IDataCacheDriver driver } change when change.Has(DriverProperties.DrivingTime) => driver.Car,
                             _ => null,
                         })
                         .Where(x => x != null)
                         .Distinct();
        }

        private void UpdateRemaining(IDataCacheCar car)
        {
            var stint = car.Stints.Count > 0 ? car.Stints[^1] : null;
            if (stint == null)
            {
                context.Clear(car, driveTimeRemaining);
                return;
            }

            var remaining = new CountingDuration(MAXIMUM_STINT_SECONDS, stint.StartSessionTime, -1, stint.StartSessionTime + MAXIMUM_STINT_SECONDS);
            context.Set(car, driveTimeRemaining, stint.Finished ? new CountingDuration(remaining.At(stint.EndSessionTime), stint.EndSessionTime, 0) : remaining);
        }

        private void UpdateDriveTime(IDataCacheCar car)
        {
            var drivers = car.Drivers.Select(x => new DriverDriveTime(x, x.DrivingTime, RemainingOf(x.DrivingTime))).ToArray();

            // Only the driver in the car counts, so the car's total counts as that driver's does.
            var counting = car.Drivers.Select(x => x.DrivingTime).FirstOrDefault(x => x.Rate != 0);
            var driven = new CountingDuration(car.Drivers.Sum(x => x.DrivingTime.Value), counting.SessionTime, counting.Rate, counting.StopTime);
            context.Set(car, driveTime, new CarDriveTime(driven, drivers));
        }

        private static CountingDuration RemainingOf(CountingDuration driven)
        {
            var remaining = Math.Max(0, MAXIMUM_DRIVER_SECONDS - driven.Value);
            if (driven.Rate == 0)
            {
                return new CountingDuration(remaining, driven.SessionTime, 0);
            }

            var usedUpAt = driven.SessionTime + remaining;
            return new CountingDuration(remaining, driven.SessionTime, -1, Math.Min(usedUpAt, driven.StopTime ?? usedUpAt));
        }
    }
}
