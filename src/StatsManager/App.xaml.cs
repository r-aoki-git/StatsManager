using System.Windows;
using StatsManager.Constants;
using StatsManager.Services;
using StatsManager.ViewModels;
using StatsManager.Views;
using Prism.Ioc;
using Prism.Regions;
using Prism.Unity;

namespace StatsManager;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        // Services
        containerRegistry.RegisterSingleton<IStatsRepository, CsvStatsRepository>();
        containerRegistry.RegisterSingleton<IFileDialogService, WpfFileDialogService>();

        // Views for Region Navigation
        containerRegistry.RegisterForNavigation<StatsListView, StatsListViewModel>();

        // Dialogs
        containerRegistry.RegisterDialog<EditRecordDialog, EditRecordDialogViewModel>(DialogNames.EditRecordDialog);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        var regionManager = Container.Resolve<IRegionManager>();
        regionManager.RequestNavigate(RegionNames.ContentRegion, nameof(StatsListView));
    }
}
