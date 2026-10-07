using HHDev.Core.NETStandard.Enums;
using HHDev.Core.NETStandard.ViewModels;
using HHDev.Core.WPF.Controls;
using HHDev.Timing.Client.Wpf.ViewModels.Filtering;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards.Interfaces;
using HHTiming.Core.CS.Components.Connection.AlkamelV2;
using HHTiming.Core.CS.UICache;
using HHTiming.Core.Definitions.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace HHDev.Timing.DemoPlugin.DemoScoreboard
{
    public class DemoScoreboardItem : BaseScoreboardItem, IEditViewModel<string>, IHighlightRow, ISectorScoreboardItem, IFilterableItem
    {
        private UICacheCar _uiCacheCar;

        public UICacheCar Car => _uiCacheCar;

        public string ModelId => _uiCacheCar.Id;

        public override string ReferenceId => _uiCacheCar.Id;

        public string CarId => _uiCacheCar.Id;
        public string CategoryId => _uiCacheCar.Category?.Id;

        public BindableSectorList Sectors { get; private set; }

        public SolidColorBrush HighlightBackground { get; set; }
        public SolidColorBrush HighlightForeground { get; set; }


        public BoundTimeDataType LastLap { get; private set; }
        public BoundTimeDataType BestLap { get; private set; }


        public DemoScoreboardItem(UICacheCar uiCacheCar)
        {
            _uiCacheCar = uiCacheCar;

            UpdateHighlightColours();

            LastLap = new BoundTimeDataType(_uiCacheCar.LastLap,
                                            x => ((ITimedType)x).Time,
                                            nameof(UICacheLap.Time),
                                            x => ((ITimedType)x).BestType,
                                            nameof(UICacheLap.BestType),
                                            new BoundTimeDataTypeInitializationContainer()
                                            {
                                                IsDeltaAble = true,
                                                IsBestable = true,
                                            });

            BestLap = new BoundTimeDataType(_uiCacheCar.BestLap,
                                            x => ((ITimedType)x).Time,
                                            nameof(UICacheLap.Time),
                                            null,
                                            null,
                                            new BoundTimeDataTypeInitializationContainer()
                                            {
                                                IsDeltaAble = true,
                                            });

            var lastSectorsInfo = new SectorListSectorTypeInfo(this,
                                                               nameof(Sectors),
                                                               eSectorTypes.LastSector,
                                                               _uiCacheCar,
                                                               null,
                                                               () => _uiCacheCar.LastSectors,
                                                               _uiCacheCar.Container.TrackDefinition,
                                                               new BoundTimeDataTypeInitializationContainer()
                                                               {
                                                                   IsBestable = true,
                                                                   IsDeltaAble = true,
                                                                   IsCurrentGetter = x =>
                                                                   {
                                                                       return x is UICacheSector s && s.IsCurrent;
                                                                   },
                                                                   IsCurrentPropertyName = "IsCurrent",
                                                               });

            var bestSectorsInfo = new SectorListSectorTypeInfo(this,
                                                               nameof(Sectors),
                                                               eSectorTypes.BestSector,
                                                               _uiCacheCar,
                                                               null,
                                                               () => _uiCacheCar.SectorStatistics,
                                                               _uiCacheCar.Container.TrackDefinition,
                                                                null,
                                                               () => new BoundTimeDataType(null,
                                                                                            x => ((UICacheSectorStatistics)x).BestSector?.Time,
                                                                                            nameof(UICacheSectorStatistics.BestSector),
                                                                                            null, null,
                                                                                            new BoundTimeDataTypeInitializationContainer()
                                                                                            {
                                                                                                IsDeltaAble = true,
                                                                                            }));

            Sectors = new BindableSectorList(new Dictionary<eSectorTypes, SectorListSectorTypeInfo>
            {
                { eSectorTypes.LastSector, lastSectorsInfo },
                { eSectorTypes.BestSector, bestSectorsInfo },
            });

            _uiCacheCar.PropertyChanged += _uiCacheCar_PropertyChanged;
        }

        private void _uiCacheCar_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(UICacheCar.LastLap))
            {
                LastLap.UpdateDataContext(_uiCacheCar.LastLap);
            }
            else if (e.PropertyName == nameof(UICacheCar.BestLap))
            {
                BestLap.UpdateDataContext(_uiCacheCar.BestLap);
            }
            else if (e.PropertyName == nameof(UICacheCar.Appearance))
            {
                UpdateHighlightColours();
            }
        }

        private void UpdateHighlightColours()
        {
            HighlightBackground = SolidColorBrushCache.GetSolidColorBrush(_uiCacheCar.Appearance.Colour);
            HighlightForeground = SolidColorBrushCache.GetSolidColorBrush(_uiCacheCar.Appearance.ForegroundColour);
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            _uiCacheCar.PropertyChanged -= _uiCacheCar_PropertyChanged;
        }



    }
}
