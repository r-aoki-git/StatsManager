using System.Collections.ObjectModel;
using System.IO;
using StatsManager.Constants;
using StatsManager.Events;
using StatsManager.Models;
using StatsManager.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;

namespace StatsManager.ViewModels;

public record PeriodFilterOption(PeriodType Value, string Label);

public class StatsListViewModel : BindableBase, INavigationAware
{
    private const string DefaultCsvRelativePath = @"Data\DataSearchResult_20261207105943800.csv";

    private readonly IStatsRepository _statsRepository;
    private readonly IDialogService _dialogService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IEventAggregator _eventAggregator;

    private readonly List<JobRatioRecord> _allRecords = new();
    private bool _isInitialized;
    private string _currentFilePath = string.Empty;
    private bool _hasUnsavedChanges;
    private string _searchKeyword = string.Empty;
    private PeriodType _selectedPeriodFilter = PeriodType.All;
    private JobRatioRecord? _selectedRecord;
    private string _displayedCountText = "0 / 0 件";
    private string _averageRatioText = "-";
    private string _maxRatioText = "-";
    private string _minRatioText = "-";

    public StatsListViewModel(
        IStatsRepository statsRepository,
        IDialogService dialogService,
        IFileDialogService fileDialogService,
        IEventAggregator eventAggregator)
    {
        _statsRepository = statsRepository;
        _dialogService = dialogService;
        _fileDialogService = fileDialogService;
        _eventAggregator = eventAggregator;

        DisplayedRecords = new ObservableCollection<JobRatioRecord>();
        PeriodFilterOptions = new List<PeriodFilterOption>
        {
            new(PeriodType.All, "すべて"),
            new(PeriodType.Monthly, "月次"),
            new(PeriodType.Yearly, "年次"),
            new(PeriodType.FiscalYear, "年度")
        };

        ClearFilterCommand = new DelegateCommand(ExecuteClearFilter);
        AddCommand = new DelegateCommand(ExecuteAdd);
        EditCommand = new DelegateCommand(ExecuteEdit, CanExecuteEditOrDelete)
            .ObservesProperty(() => SelectedRecord);
        DeleteCommand = new DelegateCommand(ExecuteDelete, CanExecuteEditOrDelete)
            .ObservesProperty(() => SelectedRecord);
        OpenCsvCommand = new DelegateCommand(ExecuteOpenCsv);
        ReloadCommand = new DelegateCommand(ExecuteReload, () => !string.IsNullOrWhiteSpace(CurrentFilePath))
            .ObservesProperty(() => CurrentFilePath);
        SaveCsvCommand = new DelegateCommand(ExecuteSaveCsv, () => !string.IsNullOrWhiteSpace(CurrentFilePath))
            .ObservesProperty(() => CurrentFilePath);
    }

    public ObservableCollection<JobRatioRecord> DisplayedRecords { get; }

    public IReadOnlyList<PeriodFilterOption> PeriodFilterOptions { get; }

    public string CurrentFilePath
    {
        get => _currentFilePath;
        private set => SetProperty(ref _currentFilePath, value);
    }

    public bool HasUnsavedChanges
    {
        get => _hasUnsavedChanges;
        private set => SetProperty(ref _hasUnsavedChanges, value);
    }

    public string SearchKeyword
    {
        get => _searchKeyword;
        set
        {
            if (SetProperty(ref _searchKeyword, value))
            {
                ApplyFilter();
            }
        }
    }

    public PeriodType SelectedPeriodFilter
    {
        get => _selectedPeriodFilter;
        set
        {
            if (SetProperty(ref _selectedPeriodFilter, value))
            {
                ApplyFilter();
            }
        }
    }

    public JobRatioRecord? SelectedRecord
    {
        get => _selectedRecord;
        set => SetProperty(ref _selectedRecord, value);
    }

    public string DisplayedCountText
    {
        get => _displayedCountText;
        private set => SetProperty(ref _displayedCountText, value);
    }

    public string AverageRatioText
    {
        get => _averageRatioText;
        private set => SetProperty(ref _averageRatioText, value);
    }

    public string MaxRatioText
    {
        get => _maxRatioText;
        private set => SetProperty(ref _maxRatioText, value);
    }

    public string MinRatioText
    {
        get => _minRatioText;
        private set => SetProperty(ref _minRatioText, value);
    }

    public DelegateCommand ClearFilterCommand { get; }
    public DelegateCommand AddCommand { get; }
    public DelegateCommand EditCommand { get; }
    public DelegateCommand DeleteCommand { get; }
    public DelegateCommand OpenCsvCommand { get; }
    public DelegateCommand ReloadCommand { get; }
    public DelegateCommand SaveCsvCommand { get; }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        if (_isInitialized)
        {
            return;
        }

        _isInitialized = true;
        var defaultPath = Path.Combine(AppContext.BaseDirectory, DefaultCsvRelativePath);
        if (File.Exists(defaultPath))
        {
            LoadFile(defaultPath);
        }
        else
        {
            PublishStatus("初期CSVファイルが見つかりませんでした。「CSVを開く」から選択してください。");
        }
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void LoadFile(string filePath)
    {
        try
        {
            var records = _statsRepository.Load(filePath);
            _allRecords.Clear();
            _allRecords.AddRange(records);

            CurrentFilePath = filePath;
            HasUnsavedChanges = false;

            ApplyFilter();
            PublishFileState();
            PublishStatus($"CSVを読み込みました（{_allRecords.Count:N0} 件）: {Path.GetFileName(filePath)}");
        }
        catch (Exception ex)
        {
            PublishStatus($"読み込みエラー: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<JobRatioRecord> query = _allRecords;

        if (SelectedPeriodFilter != PeriodType.All)
        {
            query = query.Where(r => r.PeriodType == SelectedPeriodFilter);
        }

        if (!string.IsNullOrWhiteSpace(SearchKeyword))
        {
            var keyword = SearchKeyword.Trim();
            query = query.Where(r =>
                r.Period.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.AreaCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.AreaName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                r.Note.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        DisplayedRecords.Clear();
        foreach (var item in query)
        {
            DisplayedRecords.Add(item);
        }

        RecalculateSummary();
    }

    private void RecalculateSummary()
    {
        DisplayedCountText = $"{DisplayedRecords.Count:N0} / {_allRecords.Count:N0} 件";

        if (DisplayedRecords.Count == 0)
        {
            AverageRatioText = "-";
            MaxRatioText = "-";
            MinRatioText = "-";
            return;
        }

        AverageRatioText = $"{DisplayedRecords.Average(r => r.JobOfferRatio):F2} 倍";
        MaxRatioText = $"{DisplayedRecords.Max(r => r.JobOfferRatio):F2} 倍";
        MinRatioText = $"{DisplayedRecords.Min(r => r.JobOfferRatio):F2} 倍";
    }

    private void ExecuteClearFilter()
    {
        _searchKeyword = string.Empty;
        RaisePropertyChanged(nameof(SearchKeyword));
        _selectedPeriodFilter = PeriodType.All;
        RaisePropertyChanged(nameof(SelectedPeriodFilter));
        ApplyFilter();
        PublishStatus("検索条件をクリアしました。");
    }

    private bool CanExecuteEditOrDelete() => SelectedRecord is not null;

    private void ExecuteAdd()
    {
        var newRecord = new JobRatioRecord
        {
            Period = "2026年11月",
            AreaCode = "10000",
            AreaName = "群馬県",
            JobOfferRatio = 1.00m,
            Note = string.Empty
        };

        var parameters = new DialogParameters
        {
            { "mode", "Add" },
            { "record", newRecord }
        };

        _dialogService.ShowDialog(DialogNames.EditRecordDialog, parameters, result =>
        {
            if (result.Result != ButtonResult.OK)
            {
                return;
            }

            if (result.Parameters.TryGetValue<JobRatioRecord>("record", out var created))
            {
                _allRecords.Insert(0, created);
                MarkDirty();
                ApplyFilter();
                SelectedRecord = created;
                PublishStatus($"レコードを追加しました: {created.Period}");
            }
        });
    }

    private void ExecuteEdit()
    {
        if (SelectedRecord is null)
        {
            return;
        }

        var target = SelectedRecord;
        var parameters = new DialogParameters
        {
            { "mode", "Edit" },
            { "record", target.Clone() }
        };

        _dialogService.ShowDialog(DialogNames.EditRecordDialog, parameters, result =>
        {
            if (result.Result != ButtonResult.OK)
            {
                return;
            }

            if (result.Parameters.TryGetValue<JobRatioRecord>("record", out var edited))
            {
                target.CopyFrom(edited);
                MarkDirty();
                ApplyFilter();
                SelectedRecord = target;
                PublishStatus($"レコードを更新しました: {target.Period}");
            }
        });
    }

    private void ExecuteDelete()
    {
        if (SelectedRecord is null)
        {
            return;
        }

        var removedPeriod = SelectedRecord.Period;
        _allRecords.Remove(SelectedRecord);
        SelectedRecord = null;
        MarkDirty();
        ApplyFilter();
        PublishStatus($"レコードを削除しました: {removedPeriod}");
    }

    private void ExecuteOpenCsv()
    {
        var initialDir = string.IsNullOrWhiteSpace(CurrentFilePath)
            ? AppContext.BaseDirectory
            : Path.GetDirectoryName(CurrentFilePath);

        var selectedPath = _fileDialogService.ShowOpenCsvDialog(initialDir);
        if (!string.IsNullOrWhiteSpace(selectedPath))
        {
            LoadFile(selectedPath);
        }
    }

    private void ExecuteReload()
    {
        if (!string.IsNullOrWhiteSpace(CurrentFilePath))
        {
            LoadFile(CurrentFilePath);
        }
    }

    private void ExecuteSaveCsv()
    {
        if (string.IsNullOrWhiteSpace(CurrentFilePath))
        {
            return;
        }

        try
        {
            _statsRepository.Save(CurrentFilePath, _allRecords);
            HasUnsavedChanges = false;
            PublishFileState();
            PublishStatus($"CSVを保存しました（{_allRecords.Count:N0} 件）: {Path.GetFileName(CurrentFilePath)}");
        }
        catch (Exception ex)
        {
            PublishStatus($"保存エラー: {ex.Message}");
        }
    }

    private void MarkDirty()
    {
        HasUnsavedChanges = true;
        PublishFileState();
    }

    private void PublishFileState()
    {
        _eventAggregator.GetEvent<FileStateChangedEvent>()
            .Publish(new FileStateInfo(CurrentFilePath, _allRecords.Count, HasUnsavedChanges));
    }

    private void PublishStatus(string message)
    {
        _eventAggregator.GetEvent<StatusMessageEvent>().Publish(message);
    }
}
