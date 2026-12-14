using System.Globalization;
using StatsManager.Models;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace StatsManager.ViewModels;

public class EditRecordDialogViewModel : BindableBase, IDialogAware
{
    private string _title = "レコード編集";
    private string _period = string.Empty;
    private string _areaCode = string.Empty;
    private string _areaName = string.Empty;
    private string _jobOfferRatioText = string.Empty;
    private string _note = string.Empty;
    private string _errorMessage = string.Empty;

    public EditRecordDialogViewModel()
    {
        OkCommand = new DelegateCommand(ExecuteOk);
        CancelCommand = new DelegateCommand(ExecuteCancel);
    }

    public event Action<IDialogResult>? RequestClose;

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public string Period
    {
        get => _period;
        set => SetProperty(ref _period, value);
    }

    public string AreaCode
    {
        get => _areaCode;
        set => SetProperty(ref _areaCode, value);
    }

    public string AreaName
    {
        get => _areaName;
        set => SetProperty(ref _areaName, value);
    }

    public string JobOfferRatioText
    {
        get => _jobOfferRatioText;
        set => SetProperty(ref _jobOfferRatioText, value);
    }

    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public DelegateCommand OkCommand { get; }
    public DelegateCommand CancelCommand { get; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        var mode = parameters.GetValue<string>("mode");
        Title = mode == "Add" ? "レコード新規追加" : "レコード編集";

        if (parameters.TryGetValue<JobRatioRecord>("record", out var record) && record is not null)
        {
            Period = record.Period;
            AreaCode = record.AreaCode;
            AreaName = record.AreaName;
            JobOfferRatioText = record.JobOfferRatio.ToString("0.00", CultureInfo.InvariantCulture);
            Note = record.Note;
        }
    }

    private void ExecuteOk()
    {
        if (string.IsNullOrWhiteSpace(Period))
        {
            ErrorMessage = "時点を入力してください。";
            return;
        }

        decimal.TryParse(JobOfferRatioText, NumberStyles.Number, CultureInfo.InvariantCulture, out var ratio);

        var updated = new JobRatioRecord
        {
            Period = Period.Trim(),
            AreaCode = AreaCode.Trim(),
            AreaName = AreaName.Trim(),
            JobOfferRatio = ratio,
            Note = Note.Trim()
        };

        var resultParams = new DialogParameters
        {
            { "record", updated }
        };

        RequestClose?.Invoke(new DialogResult(ButtonResult.OK, resultParams));
    }

    private void ExecuteCancel()
    {
        RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
    }
}
