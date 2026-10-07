using HHDev.Core.NETStandard.ViewModels;
using HHDev.Timing.Client.Wpf.Components.Scoreboards.TemplateManagement;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards;
using HHTiming.Core.CS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace HHDev.Timing.DemoPlugin.DemoCarStatus
{
    public class DemoCarStatusViewModel : BaseViewModel
    {
        public DemoCarStatusControl CarStatusControl { get; protected set; }

        public DemoCarStatusViewModel(IDataDistribution dataDistribution)
        {            
            CarStatusControl = new DemoCarStatusControl(dataDistribution);
            CarStatusControl.PropertyChanged += CarStatusControl_PropertyChanged;
            SetDisplayName();
        }

        private void CarStatusControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DemoCarStatusControl.CarNumber))
            {
                SetDisplayName();
            }
        }

        private void SetDisplayName()
        {
            DisplayName = "Status - " + CarStatusControl.CarNumber;
        }

        public override void CloseViewModel()
        {
            base.CloseViewModel();
            CarStatusControl.Dispose();
        }

        public override void SaveToXML(XmlElement parentXMLElement)
        {
            base.SaveToXML(parentXMLElement);
            CarStatusControl.SaveToXML(parentXMLElement, "ScoreboardControl");
        }

        public override bool LoadFromXML(XmlElement parentXMLElement)
        {
            CarStatusControl.LoadFromXML(parentXMLElement, "ScoreboardControl");
            return base.LoadFromXML(parentXMLElement);
        }
    }
}
