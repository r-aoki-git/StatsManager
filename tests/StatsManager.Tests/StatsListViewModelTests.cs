using StatsManager.Models;
using StatsManager.Services;
using StatsManager.ViewModels;
using Moq;
using Prism.Events;
using Prism.Services.Dialogs;
using Xunit;

namespace StatsManager.Tests;

public class StatsListViewModelTests
{
    private static StatsListViewModel CreateViewModel(IList<JobRatioRecord> sampleData)
    {
        var repoMock = new Mock<IStatsRepository>();
        repoMock.Setup(r => r.Load(It.IsAny<string>())).Returns(sampleData);

        var dialogMock = new Mock<IDialogService>();
        var fileDialogMock = new Mock<IFileDialogService>();
        var eventAggregator = new EventAggregator();

        var vm = new StatsListViewModel(
            repoMock.Object,
            dialogMock.Object,
            fileDialogMock.Object,
            eventAggregator);

        vm.LoadFile("dummy.csv");
        return vm;
    }

    [Fact]
    public void LoadFile_PopulatesRecordsAndSummary()
    {
        var vm = CreateViewModel(new List<JobRatioRecord>
        {
            new() { Period = "2025年1月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.20m },
            new() { Period = "2025年", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.40m },
            new() { Period = "2025年度", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.60m }
        });

        Assert.Equal(3, vm.DisplayedRecords.Count);
        Assert.Equal("3 / 3 件", vm.DisplayedCountText);
        Assert.Equal("1.40 倍", vm.AverageRatioText);
        Assert.Equal("1.60 倍", vm.MaxRatioText);
        Assert.Equal("1.20 倍", vm.MinRatioText);
    }

    [Fact]
    public void SelectedPeriodFilter_FiltersByPeriodType()
    {
        var vm = CreateViewModel(new List<JobRatioRecord>
        {
            new() { Period = "2025年1月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.20m },
            new() { Period = "2025年2月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.30m },
            new() { Period = "2025年度", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.50m }
        });

        vm.SelectedPeriodFilter = PeriodType.Monthly;

        Assert.Equal(2, vm.DisplayedRecords.Count);
        Assert.All(vm.DisplayedRecords, r => Assert.Equal(PeriodType.Monthly, r.PeriodType));
        Assert.Equal("2 / 3 件", vm.DisplayedCountText);
    }

    [Fact]
    public void DeleteCommand_RemovesSelectedRecordAndMarksDirty()
    {
        var vm = CreateViewModel(new List<JobRatioRecord>
        {
            new() { Period = "2025年1月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.20m },
            new() { Period = "2025年2月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.40m }
        });

        Assert.False(vm.DeleteCommand.CanExecute());

        vm.SelectedRecord = vm.DisplayedRecords[0];
        Assert.True(vm.DeleteCommand.CanExecute());

        vm.DeleteCommand.Execute();

        Assert.Single(vm.DisplayedRecords);
        Assert.True(vm.HasUnsavedChanges);
        Assert.Equal("1 / 1 件", vm.DisplayedCountText);
    }
}
