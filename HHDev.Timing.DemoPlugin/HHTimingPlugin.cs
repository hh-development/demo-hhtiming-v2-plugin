using HHDev.Core.WPF.Layout;
using HHDev.Core.WPF.Plugins;
using HHDev.Timing.Client.Wpf.Helpers;
using HHDev.Timing.Client.Wpf.PluginFramework.Interfaces;
using HHDev.Timing.DemoPlugin.DemoCarStatus;
using HHDev.Timing.DemoPlugin.DemoScoreboard;
using System;
using System.Collections.Generic;

namespace HHDev.Timing.DemoPlugin;

public class HHTimingPlugin : IHHTimingPlugin, ICustomizeUserInterfacePlugin
{
    private List<RibbonPageModel> _ribbonPages;
    private List<ViewModelMapping> _viewModelAndViewMappings;

    public Guid PluginId => Guid.Parse("{94C5AC56-CA12-4519-A4CA-B29F658162D5}");

    public string Name => "HHTiming Demo Plugin";

    public string AutoUpdateKey => "HHT-Demo";

    public List<RibbonPageModel> RibbonPages => _ribbonPages ??= CreateRibbonPages();

    public List<Type> TypesForRegistration { get; } = new List<Type>();

    public List<ViewModelMapping> ViewModelAndViewMappings => _viewModelAndViewMappings ??= CreateViewModelAndViewMappings();

    public List<string> IconSearchProjects { get; } = ["HHDev.Timing.DemoPlugin"];

#pragma warning disable CS0067
    public event EventHandler<AddNewDocumentEventArgs> AddNewDocument;
#pragma warning restore CS0067

    private static List<ViewModelMapping> CreateViewModelAndViewMappings()
    {
        return new List<ViewModelMapping>
        {
            new(typeof(DemoScoreboardViewModel), typeof(DemoScoreboardView), "scoreboard-main"),
            new(typeof(DemoCarStatusViewModel), typeof(DemoCarStatusView), "car-status-display")
        };
    }

    private static List<RibbonPageModel> CreateRibbonPages()
    {
        var mainRibbonPage = new RibbonPageModel("HHTiming Demo Plugin");
        var displayGroup = new RibbonPageGroupModel("Displays");
        mainRibbonPage.Groups.Add(displayGroup);
        displayGroup.Children.Add(HHTimingRibbonBarHelpers.CreateOpenViewRibbonButtonModel<DemoScoreboardView>("Demo Scoreboard"));
        displayGroup.Children.Add(HHTimingRibbonBarHelpers.CreateOpenViewRibbonButtonModel<DemoCarStatusView>("Demo Car Status"));

        return new List<RibbonPageModel> { mainRibbonPage };
    }
}