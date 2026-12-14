using System.IO;
using StatsManager.Constants;
using StatsManager.Events;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;

namespace StatsManager.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private const string BaseTitle = "群馬県 統計データ管理ツール";
    private readonly IRegionManager _regionManager;

    private string _windowTitle = BaseTitle;
    private string _currentFileName = "未読込";
    private bool _hasUnsavedChanges;
    private string _statusMessage = "準備完了";
    private string _totalRecordText = "全 0 件";

    public MainWindowViewModel(IRegionManager regionManager, IEventAggregator eventAggregator)
    {
        _regionManager = regionManager;
        NavigateCommand = new DelegateCommand<string>(ExecuteNavigate);

        eventAggregator.GetEvent<StatusMessageEvent>().Subscribe(OnStatusMessageReceived);
        eventAggregator.GetEvent<FileStateChangedEvent>().Subscribe(OnFileStateChanged);
    }

    public string WindowTitle
    {
        get => _windowTitle;
        private set => SetProperty(ref _windowTitle, value);
    }

    public string CurrentFileName
    {
        get => _currentFileName;
        private set => SetProperty(ref _currentFileName, value);
    }

    public bool HasUnsavedChanges
    {
        get => _hasUnsavedChanges;
        private set => SetProperty(ref _hasUnsavedChanges, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string TotalRecordText
    {
        get => _totalRecordText;
        private set => SetProperty(ref _totalRecordText, value);
    }

    public DelegateCommand<string> NavigateCommand { get; }

    private void ExecuteNavigate(string? viewName)
    {
        if (string.IsNullOrWhiteSpace(viewName))
        {
            return;
        }

        _regionManager.RequestNavigate(RegionNames.ContentRegion, viewName);
    }

    private void OnStatusMessageReceived(string message)
    {
        StatusMessage = message;
    }

    private void OnFileStateChanged(FileStateInfo info)
    {
        CurrentFileName = string.IsNullOrWhiteSpace(info.FilePath)
            ? "未読込"
            : Path.GetFileName(info.FilePath);
        HasUnsavedChanges = info.HasUnsavedChanges;
        TotalRecordText = $"全 {info.TotalCount:N0} 件";
        WindowTitle = info.HasUnsavedChanges ? $"{BaseTitle} *" : BaseTitle;
    }
}
