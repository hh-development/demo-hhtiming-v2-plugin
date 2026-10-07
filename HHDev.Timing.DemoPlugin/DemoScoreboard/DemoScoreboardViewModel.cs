using HHDev.Core.NETStandard.ViewModels;
using HHDev.Timing.Client.Wpf.Components.Scoreboards.TemplateManagement;
using HHDev.Timing.Client.Wpf.ViewModels.Filtering;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards;
using HHDev.Timing.Client.Wpf.ViewModels.Scoreboards.MainScoreboard;
using HHTiming.Core.CS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace HHDev.Timing.DemoPlugin.DemoScoreboard
{
    public class DemoScoreboardViewModel : BaseViewModel, IFilterableDisplay
    {
        public DemoScoreboardControl ScoreboardControl { get; protected set; }

        public FilterTreeViewModel Filter => ScoreboardControl.Filter;

        public DemoScoreboardViewModel(IDataDistribution dataDistribution)
        {
            IsNameEditable = true;
            DisplayName = "Demo Scoreboard";
            ScoreboardControl = new DemoScoreboardControl(dataDistribution);
        }

        public override void CloseViewModel()
        {
            base.CloseViewModel();
            ScoreboardControl.Dispose();
        }

        public override void SaveToXML(XmlElement parentXMLElement)
        {
            base.SaveToXML(parentXMLElement);

            ScoreboardControl.SaveToXML(parentXMLElement, "ScoreboardControl");
        }

        public override bool LoadFromXML(XmlElement parentXMLElement)
        {
            ScoreboardControl.LoadFromXML(parentXMLElement, "ScoreboardControl");

            return base.LoadFromXML(parentXMLElement);
        }
    }
}
