using HHDev.Timing.Plugins.Calculators;
using HHDev.Timing.Plugins.DataCache;
using System.Collections.Generic;
using System.Linq;

namespace HHDev.Timing.DemoPlugin.Laps;

// Car.Custom.FourthBestLap: the car's fourth fastest lap. It points at the lap, so the scoreboard and views read the lap
// itself, e.g. Car.Custom.FourthBestLap.Time.
public sealed class FourthBestLapCalculator : ISessionCalculatorDefinition
{
    public const string PROPERTY_NAME = "FourthBestLap";

    private const int RANK = 4;

    private CustomPropertyRef<IDataCacheLap> _fourthBestLap;

    public void DeclareProperties(ICustomPropertyBuilder builder)
    {
        _fourthBestLap = builder.Declare<IDataCacheLap>(eEntityKind.Car,
                                                        PROPERTY_NAME,
                                                        new CustomPropertyOptions
                                                        {
                                                            DisplayName = "Fourth Best Lap",
                                                            Description = "The car's fourth fastest lap (demo plugin).",
                                                        });
    }

    public ISessionCalculator CreateCalculator(ISessionCalculatorContext context) => new Calculator(context, _fourthBestLap);

    private sealed class Calculator(ISessionCalculatorContext context, CustomPropertyRef<IDataCacheLap> fourthBestLap) : ISessionCalculator
    {
        public void Handle(IReadOnlyList<SessionEvent> events)
        {
            foreach (var car in CarsToUpdate(events))
            {
                var lap = car.Laps.Where(x => x.IsCompleted && x.IsDeleted == false && x.Time != null)
                             .OrderBy(x => x.Time)
                             .ThenBy(x => x.LapNumber)
                             .Skip(RANK - 1)
                             .FirstOrDefault();
                if (lap == null)
                {
                    context.Clear(car, fourthBestLap);
                }
                else
                {
                    context.Set(car, fourthBestLap, lap);
                }
            }
        }

        // every car after a load; otherwise the cars whose laps were completed, retimed or deleted
        private IEnumerable<IDataCacheCar> CarsToUpdate(IReadOnlyList<SessionEvent> events)
        {
            if (events.Any(x => x is Loaded or BulkEnded or Reset))
            {
                return context.Session.Cars;
            }

            return events.Select(x => x switch
                         {
                             Added { Entity: IDataCacheLap { IsCompleted: true } lap } => lap.Car,
                             Changed { Entity: IDataCacheLap lap } change when change.Has(LapProperties.IsCompleted)
                                 || change.Has(LapProperties.Time) || change.Has(LapProperties.IsDeleted) => lap.Car,
                             _ => null,
                         })
                         .Where(x => x != null)
                         .Distinct();
        }
    }
}
