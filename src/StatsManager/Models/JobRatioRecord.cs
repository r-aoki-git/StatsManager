using Prism.Mvvm;

namespace StatsManager.Models;

/// <summary>
/// 有効求人倍率の1レコードを表すモデル。
/// </summary>
public class JobRatioRecord : BindableBase
{
    private string _period = string.Empty;
    private string _areaCode = "10000";
    private string _areaName = "群馬県";
    private decimal _jobOfferRatio;
    private string _note = string.Empty;

    public string Period
    {
        get => _period;
        set
        {
            if (SetProperty(ref _period, value))
            {
                RaisePropertyChanged(nameof(PeriodType));
                RaisePropertyChanged(nameof(PeriodTypeDisplay));
            }
        }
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

    public decimal JobOfferRatio
    {
        get => _jobOfferRatio;
        set => SetProperty(ref _jobOfferRatio, value);
    }

    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public PeriodType PeriodType
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Period))
            {
                return PeriodType.All;
            }

            if (Period.EndsWith("月", StringComparison.Ordinal))
            {
                return PeriodType.Monthly;
            }

            if (Period.EndsWith("年度", StringComparison.Ordinal))
            {
                return PeriodType.FiscalYear;
            }

            if (Period.EndsWith("年", StringComparison.Ordinal))
            {
                return PeriodType.Yearly;
            }

            return PeriodType.All;
        }
    }

    public string PeriodTypeDisplay => PeriodType switch
    {
        PeriodType.Monthly => "月次",
        PeriodType.Yearly => "年次",
        PeriodType.FiscalYear => "年度",
        _ => "その他"
    };

    public JobRatioRecord Clone()
    {
        return new JobRatioRecord
        {
            Period = Period,
            AreaCode = AreaCode,
            AreaName = AreaName,
            JobOfferRatio = JobOfferRatio,
            Note = Note
        };
    }

    public void CopyFrom(JobRatioRecord source)
    {
        Period = source.Period;
        AreaCode = source.AreaCode;
        AreaName = source.AreaName;
        JobOfferRatio = source.JobOfferRatio;
        Note = source.Note;
    }
}
