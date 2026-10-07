using HHDev.Timing.Client.Wpf.ViewModels;
using HHTiming.Core.CS;
using HHTiming.Core.CS.UICache;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace HHDev.Timing.DemoPlugin.DemoCarStatus
{
    public class DemoCarStatusControl : BaseUICacheReferencingControl, INotifyPropertyChanged
    {
        private string _carNumber;

#pragma warning disable CS0067 // The event 'DemoCarStatusControl.PropertyChanged' is never used
        public event PropertyChangedEventHandler PropertyChanged;
#pragma warning restore CS0067 // The event 'DemoCarStatusControl.PropertyChanged' is never used

        public string CarNumber
        {
            get
            {
                return _carNumber;
            }
            set
            {
                if (_carNumber != value)
                {
                    _carNumber = value;
                    ResetSelectedCar();
                }
            }
        }

        public UICacheCar SelectedCar { get; set; }

        public DemoCarStatusControl(IDataDistribution dataDistribution)
            : base(dataDistribution)
        {            
            CarNumber = "7";
            Initialize();
        }

        private void ResetSelectedCar()
        {
            SelectedCar = _currentUiCache?.Cars.FirstOrDefault(c => c.Id == CarNumber);
        }

        protected override void BeforeUpdateUICacheReference()
        {
            base.BeforeUpdateUICacheReference();

            if (_currentUiCache != null)
            {
                _currentUiCache.Cars.CollectionChanged -= Cars_CollectionChanged;
            }
        }

        protected override void AfterUpdateUICacheReference()
        {
            base.AfterUpdateUICacheReference();

            if (_currentUiCache != null)
            {
                _currentUiCache.Cars.CollectionChanged += Cars_CollectionChanged;
                ResetSelectedCar();
            }
        }

        private void Cars_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            ResetSelectedCar();
        }

        public virtual void SaveToXML(XmlElement parentXMLElement, string scoreboardControlName)
        {
            var scoreboardControlElement = parentXMLElement.OwnerDocument.CreateElement(scoreboardControlName);
            parentXMLElement.AppendChild(scoreboardControlElement);

            scoreboardControlElement.SetAttribute("CarNumber", CarNumber);
        }

        public virtual void LoadFromXML(XmlElement parentXMLElement, string scoreboardControlName)
        {
            var scoreboardElement = parentXMLElement[scoreboardControlName];

            if (scoreboardElement == null)
            {
                return;
            }

            var carNumberElement = scoreboardElement.GetAttribute("CarNumber");
            if (string.IsNullOrEmpty(carNumberElement) == false)
            {
                CarNumber = carNumberElement;
            }                
        }

    }
}
