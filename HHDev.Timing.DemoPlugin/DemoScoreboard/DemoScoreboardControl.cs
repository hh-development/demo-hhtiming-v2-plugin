using HHDev.Core.NETStandard.Extensions;
using HHDev.Timing.Client.Wpf.Components.Columns;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards.MainScoreboard;
using HHTiming.Core.CS;
using HHTiming.Core.CS.UICache;
using HHTiming.Core.Definitions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HHDev.Timing.DemoPlugin.DemoScoreboard
{
    public class DemoScoreboardControl : BaseScoreboardControl<UICacheCar, DemoScoreboardItem, string>
    {
        public DemoScoreboardControl(IDataDistribution dataDistribution) : base(dataDistribution)
        {
            DefaultSortFieldName = "Car.Position";
            Initialize();
        }

        protected override string GetIdFromModel(UICacheCar model)
        {
            return model.Id;
        }

        protected override DemoScoreboardItem GetNewScoreboardItem(UICacheCar model)
        {
            return new DemoScoreboardItem(model);
        }

        protected override IReadOnlyHHObservableCollection<UICacheCar> GetItems()
        {
            return _currentUiCache.Cars;
        }

        protected override List<BaseScoreboardColumn> GetScoreboardColumns()
        {
            var columns = new List<BaseScoreboardColumn>()
            {
                new StringScoreboardColumn() { HeaderText = "P", FieldName = "Car.Position" },
                new StringScoreboardColumn() { HeaderText = "PIC", FieldName = "Car.PositionInClass" },
                new StringScoreboardColumn() { HeaderText = "#", FieldName = "Car.Appearance.DisplayName" },
                new StringScoreboardColumn() { HeaderText = "Driver", FieldName = "Car.CurrentDriver.Appearance.DisplayName" },
                new StringScoreboardColumn() { HeaderText = "Team", FieldName = "Car.Team.Appearance.DisplayName" },
                new StringScoreboardColumn() { HeaderText = "Car Man.", FieldName = "Car.CarManufacturer.Appearance.DisplayName" },
                new StringScoreboardColumn() { HeaderText = "Cat", FieldName = "Car.Category.Appearance.DisplayName", BackgroundBindingPath= "Car.Category.Appearance.Colour", ForegroundBindingPath = "Car.Category.Appearance.ForegroundColour" },
                new TimeDataTypeScoreboardColumn() { HeaderText = "Last", FieldName = "LastLap" },
                new StringScoreboardColumn() { HeaderText = "Laps", FieldName = "Car.NumberOfLapsCompleted" },
                new TimeDataTypeScoreboardColumn() { HeaderText = "Best", FieldName = "BestLap" },

                new SectorScoreboardColumn(nameof(MainScoreboardItem.Sectors), eSectorTypes.LastSector),
                new SectorScoreboardColumn(nameof(MainScoreboardItem.Sectors), eSectorTypes.BestSector),
            };

            return columns;
        }
    }
}
