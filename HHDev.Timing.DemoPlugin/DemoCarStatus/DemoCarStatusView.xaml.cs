using HHDev.Core.WPF.Controls.Ribbon;
using HHDev.Core.WPF.Layout;
using HHDev.Core.WPF.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HHDev.Timing.DemoPlugin.DemoCarStatus
{
    /// <summary>
    /// Interaction logic for DemoCarStatusView.xaml
    /// </summary>
    public partial class DemoCarStatusView : BaseView
    {
        public DemoCarStatusView()
        {
            InitializeComponent();
        }

        protected override IEnumerable<object> BuildRibbonPageGroups()
        {
            var appearanceGroup = new RibbonPageGroupModel("Appearance");
            appearanceGroup.Children.Add(new HHRibbonTextboxModel(this, new RibbonTextboxConfig() { EditValueBinding = "CarStatusControl.CarNumber" }));
            return [appearanceGroup];
        }
    }
}
