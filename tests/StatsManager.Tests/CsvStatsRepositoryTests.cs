using StatsManager.Models;
using StatsManager.Services;
using Xunit;

namespace StatsManager.Tests;

public class CsvStatsRepositoryTests
{
    [Fact]
    public void Load_BundledGunmaCsv_ReturnsAll788Records()
    {
        var csvPath = Path.Combine(AppContext.BaseDirectory, "Data", "DataSearchResult_20261207105943800.csv");
        var repository = new CsvStatsRepository();

        var records = repository.Load(csvPath);

        Assert.Equal(788, records.Count);
        Assert.Equal("1963年1月", records[0].Period);
        Assert.Equal("群馬県", records[0].AreaName);
        Assert.Equal(0.90m, records[0].JobOfferRatio);
        Assert.Equal(PeriodType.Monthly, records[0].PeriodType);
    }

    [Fact]
    public void SaveAndLoad_SimpleRecords_RoundTripsSuccessfully()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"gunma_test_{Guid.NewGuid():N}.csv");
        var repository = new CsvStatsRepository();
        var original = new List<JobRatioRecord>
        {
            new() { Period = "2026年1月", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.35m, Note = "通常" },
            new() { Period = "2025年度", AreaCode = "10000", AreaName = "群馬県", JobOfferRatio = 1.26m, Note = "" }
        };

        try
        {
            repository.Save(tempPath, original);
            var loaded = repository.Load(tempPath);

            Assert.Equal(2, loaded.Count);
            Assert.Equal("2026年1月", loaded[0].Period);
            Assert.Equal(1.35m, loaded[0].JobOfferRatio);
            Assert.Equal("通常", loaded[0].Note);
            Assert.Equal(PeriodType.FiscalYear, loaded[1].PeriodType);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }
}
