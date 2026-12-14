using HHDev.Timing.Plugins.Displays;
using HHDev.Timing.Plugins.Wpf.Displays;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Data;

namespace HHDev.Timing.DemoPlugin.DriveTimeRemaining;

public partial class DriveTimeRemainingView : UserControl
{
    private readonly IDisplayContext _context;
    private readonly ObservableCollection<SessionCar> _rows = [];
    private IReadOnlyList<IDisplaySession> _watched = [];

    public DriveTimeRemainingView(IDisplayContext context, DriveTimeRemainingOptions options)
    {
        _context = context;
        Options = options;
        DataContext = context;
        InitializeComponent();
        Rows.Source = _rows;
        _context.PropertyChanged += Context_PropertyChanged;
        _context.Filter.Changed += Filter_Changed;
        Watch(_context.Sessions);
        Rebuild();
    }

    public DriveTimeRemainingOptions Options { get; }

    private CollectionViewSource Rows => (CollectionViewSource)Resources["Rows"];

    public void Detach()
    {
        _context.PropertyChanged -= Context_PropertyChanged;
        _context.Filter.Changed -= Filter_Changed;
        Watch([]);
    }

    private void Context_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(IDisplayContext.Sessions) or nameof(IDisplayContext.CombineSessions))
        {
            Watch(_context.Sessions);
            Rebuild();
        }
    }

    private void Filter_Changed(object sender, EventArgs e)
    {
        Rebuild();
    }

    private void Cars_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        Rebuild();
    }

    // A session's list of cars tells when a car joins it.
    private void Watch(IReadOnlyList<IDisplaySession> sessions)
    {
        foreach (var session in _watched)
        {
            if (session.Cars is INotifyCollectionChanged cars)
            {
                cars.CollectionChanged -= Cars_CollectionChanged;
            }
        }

        _watched = sessions;
        foreach (var session in _watched)
        {
            if (session.Cars is INotifyCollectionChanged cars)
            {
                cars.CollectionChanged += Cars_CollectionChanged;
            }
        }
    }

    // The rows are the cars of each session that the filter leaves in; with Combine sessions unticked they are grouped by
    // session. A row binds to its car, so the times update without a rebuild.
    private void Rebuild()
    {
        _rows.Clear();
        foreach (var session in _context.Sessions)
        {
            foreach (var car in session.Cars)
            {
                if (_context.Filter.Matches(car))
                {
                    _rows.Add(new SessionCar(session, car));
                }
            }
        }

        var groups = Rows.View.GroupDescriptions;
        groups.Clear();
        if (_context.CombineSessions == false)
        {
            groups.Add(new PropertyGroupDescription(nameof(SessionCar.Session)));
        }
    }
}
